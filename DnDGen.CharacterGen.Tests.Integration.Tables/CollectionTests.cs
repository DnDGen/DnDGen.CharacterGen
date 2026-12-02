using DnDGen.Infrastructure.Mappers.Collections;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables
{
    [TestFixture]
    public abstract class CollectionTests : TableTests
    {
        protected CollectionMapper collectionsMapper;

        protected Dictionary<string, IEnumerable<string>> table;
        protected Dictionary<int, string> indices;
        protected virtual string collectionNamePrefix => string.Empty;

        [SetUp]
        public void CollectionSetup()
        {
            collectionsMapper = GetNewInstanceOf<CollectionMapper>();

            table = GetTable(tableName);
            indices = [];
        }

        public abstract void CollectionNames();

        protected Dictionary<string, IEnumerable<string>> GetTable(string table)
        {
            return collectionsMapper.Map(Config.Name, table);
        }

        protected void AssertCollectionNames(IEnumerable<string> names)
        {
            var expectedNames = names.Select(GetCollectionName).ToArray();
            var actualNames = table.Keys.Where(name => name.StartsWith(collectionNamePrefix, StringComparison.Ordinal));

            AssertUnique(expectedNames);
            AssertCollection(actualNames, expectedNames);
        }

        protected IEnumerable<string> GetCollection(string name) => table[GetCollectionName(name)];

        private string GetCollectionName(string name) => collectionNamePrefix + name;

        private void AssertUnique(IEnumerable<string> collection)
        {
            var duplicateItems = collection.Where(s => collection.Count(c => c == s) > 1);
            var duplicates = string.Join(", ", duplicateItems.Distinct());

            Assert.That(collection, Is.Unique, $"Collection is not distinct: {duplicates}");
        }

        protected virtual void PopulateIndices(IEnumerable<string> collection)
        {
            for (var i = 0; i < collection.Count(); i++)
                indices[i] = string.Empty;
        }

        public virtual void AssertCollection(string name, params string[] collection)
        {
            var collectionName = GetCollectionName(name);
            Assert.That(table.Keys, Contains.Item(collectionName), tableName);
            AssertCollection(table[collectionName], collection);
        }

        protected void AssertCollection(IEnumerable<string> actual, IEnumerable<string> expected)
        {
            Assert.That(actual, Is.EquivalentTo(expected));
        }

        public virtual void AssertOrderedCollection(string name, params string[] expected)
        {
            var collectionName = GetCollectionName(name);
            Assert.That(table.Keys, Contains.Item(collectionName), tableName);

            PopulateIndices(expected);
            var actual = table[collectionName].ToArray();

            foreach (var index in indices.Keys.OrderBy(k => k))
            {
                var message = $"Index {index}";
                if (!string.IsNullOrEmpty(indices[index]))
                    message += $" ({indices[index]})";

                Assert.That(actual[index], Is.EqualTo(expected[index]), message);
            }

            Assert.That(table[name], Is.EqualTo(expected));
        }

        public virtual void AssertDistinctCollection(string name, params string[] expected)
        {
            AssertUnique(expected);
            AssertCollection(name, expected);
            AssertUnique(table[GetCollectionName(name)]);
        }
    }
}