using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Combats;
using DnDGen.CharacterGen.Feats;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using Moq;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Unit.Combats
{
    [TestFixture]
    public class SavingThrowsGeneratorTests
    {
        private Mock<ICollectionSelector> mockCollectionsSelector;
        private ISavingThrowsGenerator savingThrowsGenerator;
        private CharacterClass characterClass;
        private List<Feat> feats;
        private Dictionary<string, Ability> stats;
        private List<string> allSaveFeats;
        private List<string> reflexSaveFeats;
        private List<string> fortitudeSaveFeats;
        private List<string> willSaveFeats;
        private List<string> strongReflex;
        private List<string> strongFortitude;
        private List<string> strongWill;

        [SetUp]
        public void Setup()
        {
            mockCollectionsSelector = new Mock<ICollectionSelector>();
            savingThrowsGenerator = new SavingThrowsGenerator(mockCollectionsSelector.Object);
            characterClass = new CharacterClass();
            feats = new List<Feat>();
            stats = new Dictionary<string, Ability>();
            allSaveFeats = new List<string>();
            reflexSaveFeats = new List<string>();
            fortitudeSaveFeats = new List<string>();
            willSaveFeats = new List<string>();
            strongFortitude = new List<string>();
            strongReflex = new List<string>();
            strongWill = new List<string>();

            stats[AbilityConstants.Constitution] = new Ability(AbilityConstants.Constitution);
            stats[AbilityConstants.Dexterity] = new Ability(AbilityConstants.Dexterity);
            stats[AbilityConstants.Wisdom] = new Ability(AbilityConstants.Wisdom);
            characterClass.Name = "class name";
            characterClass.Level = 600;
            allSaveFeats.Add("other feat");
            reflexSaveFeats.Add("other feat");
            fortitudeSaveFeats.Add("other feat");
            willSaveFeats.Add("other feat");

            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, GroupConstants.SavingThrows))
                .Returns(allSaveFeats);
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, SavingThrowConstants.Fortitude))
                .Returns(fortitudeSaveFeats);
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, SavingThrowConstants.Reflex))
                .Returns(reflexSaveFeats);
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.FeatGroups, SavingThrowConstants.Will))
                .Returns(willSaveFeats);
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, SavingThrowConstants.Fortitude))
                .Returns(strongFortitude);
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, SavingThrowConstants.Reflex))
                .Returns(strongReflex);
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, SavingThrowConstants.Will))
                .Returns(strongWill);
        }

        [Test]
        public void ApplyStatBonuses()
        {
            stats[AbilityConstants.Constitution].Value = 9266;
            stats[AbilityConstants.Dexterity].Value = 90210;
            stats[AbilityConstants.Wisdom].Value = -42;

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(4828));
            Assert.That(savingThrows.Reflex, Is.EqualTo(45300));
            Assert.That(savingThrows.Will, Is.EqualTo(174));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void StrongSaveBonuses([Range(1, 20)] int level)
        {
            var saveBonus = level / 2 + 2;

            characterClass.Level = level;
            strongFortitude.Add(characterClass.Name);

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(saveBonus));
        }

        [Test]
        public void WeakSaveBonuses([Range(1, 20)] int level)
        {
            var saveBonus = level / 3;

            characterClass.Level = level;
            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(saveBonus));
        }

        [Test]
        public void ApplyStrongCharacterClassFortitudeBonus()
        {
            strongFortitude.Add(characterClass.Name);

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(302));
            Assert.That(savingThrows.Reflex, Is.EqualTo(200));
            Assert.That(savingThrows.Will, Is.EqualTo(200));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyWeakCharacterClassFortitudeBonus()
        {
            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(200));
            Assert.That(savingThrows.Reflex, Is.EqualTo(200));
            Assert.That(savingThrows.Will, Is.EqualTo(200));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyStrongCharacterClassReflexBonus()
        {
            strongReflex.Add(characterClass.Name);

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(200));
            Assert.That(savingThrows.Reflex, Is.EqualTo(302));
            Assert.That(savingThrows.Will, Is.EqualTo(200));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyWeakCharacterClassReflexBonus()
        {
            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(200));
            Assert.That(savingThrows.Reflex, Is.EqualTo(200));
            Assert.That(savingThrows.Will, Is.EqualTo(200));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyStrongCharacterClassWillBonus()
        {
            strongWill.Add(characterClass.Name);

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(200));
            Assert.That(savingThrows.Reflex, Is.EqualTo(200));
            Assert.That(savingThrows.Will, Is.EqualTo(302));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyWeakCharacterClassWillBonus()
        {
            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(200));
            Assert.That(savingThrows.Reflex, Is.EqualTo(200));
            Assert.That(savingThrows.Will, Is.EqualTo(200));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyFeatBonuses()
        {
            SetUpFeats();

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(208));
            Assert.That(savingThrows.Reflex, Is.EqualTo(210));
            Assert.That(savingThrows.Will, Is.EqualTo(212));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        private void SetUpFeats()
        {
            for (var i = 0; i < 8; i++)
            {
                var feat = new Feat();
                feat.Name = string.Format("Feat{0}", i);
                feat.Power = i + 1;

                feats.Add(feat);
            }

            feats[0].Foci = new[] { FeatConstants.Foci.All };
            feats[1].Foci = new[] { SavingThrowConstants.Fortitude };
            feats[2].Foci = new[] { SavingThrowConstants.Reflex };
            feats[3].Foci = new[] { SavingThrowConstants.Will };

            allSaveFeats.Add(feats[0].Name);
            allSaveFeats.Add(feats[1].Name);
            allSaveFeats.Add(feats[2].Name);
            allSaveFeats.Add(feats[3].Name);
            fortitudeSaveFeats.Add(feats[4].Name);
            reflexSaveFeats.Add(feats[5].Name);
            willSaveFeats.Add(feats[6].Name);
        }

        [Test]
        public void CircumstantialBonusIfFeatHaveQualifications()
        {
            SetUpFeats();

            feats[0].Foci = new[] { FeatConstants.Foci.All + " against thing" };
            feats[1].Foci = new[] { SavingThrowConstants.Fortitude + " against thing" };
            feats[2].Foci = new[] { SavingThrowConstants.Reflex + " against thing" };
            feats[3].Foci = new[] { SavingThrowConstants.Will + " against thing" };

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(205));
            Assert.That(savingThrows.Reflex, Is.EqualTo(206));
            Assert.That(savingThrows.Will, Is.EqualTo(207));
            Assert.That(savingThrows.CircumstantialBonus, Is.True);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void DoNotOverwriteCircumstantialBonus()
        {
            SetUpFeats();

            feats[0].Foci = new[] { FeatConstants.Foci.All + " against thing" };

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(207));
            Assert.That(savingThrows.Reflex, Is.EqualTo(209));
            Assert.That(savingThrows.Will, Is.EqualTo(211));
            Assert.That(savingThrows.CircumstantialBonus, Is.True);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void ApplyAllBonuses()
        {
            stats[AbilityConstants.Constitution].Value = 9266;
            stats[AbilityConstants.Dexterity].Value = 90210;
            stats[AbilityConstants.Wisdom].Value = -42;

            strongWill.Add(characterClass.Name);
            strongFortitude.Add(characterClass.Name);

            SetUpFeats();

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(4938));
            Assert.That(savingThrows.Reflex, Is.EqualTo(45310));
            Assert.That(savingThrows.Will, Is.EqualTo(288));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.True);
        }

        [Test]
        public void CharactersWithoutConstitutionDoNotHaveFortitudeSaves()
        {
            stats.Remove(AbilityConstants.Constitution);

            stats[AbilityConstants.Dexterity].Value = 90210;
            stats[AbilityConstants.Wisdom].Value = -42;

            strongWill.Add(characterClass.Name);
            strongFortitude.Add(characterClass.Name);

            SetUpFeats();

            var savingThrows = savingThrowsGenerator.GenerateWith(characterClass, feats, stats);
            Assert.That(savingThrows.Fortitude, Is.EqualTo(0));
            Assert.That(savingThrows.Reflex, Is.EqualTo(45310));
            Assert.That(savingThrows.Will, Is.EqualTo(288));
            Assert.That(savingThrows.CircumstantialBonus, Is.False);
            Assert.That(savingThrows.HasFortitudeSave, Is.False);
        }
    }
}
