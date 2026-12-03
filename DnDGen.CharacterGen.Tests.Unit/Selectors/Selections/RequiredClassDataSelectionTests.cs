using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class RequiredClassDataSelectionTests
    {
        private RequiredClassDataSelection selection;

        [SetUp]
        public void Setup()
        {
            selection = new RequiredClassDataSelection();
        }

        [Test]
        public void SelectionIsInitialized()
        {
            Assert.That(selection.CharacterClass, Is.Empty);
            Assert.That(selection.Level, Is.EqualTo(0));
        }

        [Test]
        public void SectionCountIs2()
        {
            Assert.That(selection.SectionCount, Is.EqualTo(2));
        }

        [Test]
        public void SeparatorIsHash()
        {
            Assert.That(selection.Separator, Is.EqualTo('#'));
        }

        [Test]
        public void DelimiterIsPipe()
        {
            Assert.That(RequiredClassDataSelection.Delimiter, Is.EqualTo('|'));
        }

        [Test]
        public void Map_FromString_ReturnsSelection()
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.RequiredClassData.CharacterClassIndex] = "class 1";
            data[DataIndexConstants.RequiredClassData.LevelIndex] = "3";

            var newSelection = RequiredClassDataSelection.Map(data);
            Assert.That(newSelection.CharacterClass, Is.EqualTo("class 1"));
            Assert.That(newSelection.Level, Is.EqualTo(3));
        }

        [Test]
        public void Map_FromSelection_ReturnsString()
        {
            var newSelection = new RequiredClassDataSelection { CharacterClass = "class 1", Level = 3 };

            var data = RequiredClassDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "class 1", "3" }));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var data = new string[selection.SectionCount];
            data[DataIndexConstants.RequiredClassData.CharacterClassIndex] = "class 1";
            data[DataIndexConstants.RequiredClassData.LevelIndex] = "3";

            var newSelection = selection.MapTo(data);
            Assert.That(newSelection.CharacterClass, Is.EqualTo("class 1"));
            Assert.That(newSelection.Level, Is.EqualTo(3));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var newSelection = new RequiredClassDataSelection { CharacterClass = "class 1", Level = 3 };

            var data = selection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "class 1", "3" }));
        }
    }
}
