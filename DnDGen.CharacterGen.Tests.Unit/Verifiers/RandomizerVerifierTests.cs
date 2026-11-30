using DnDGen.CharacterGen.Alignments;
using DnDGen.CharacterGen.Alignments.Randomizers;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.ClassNames;
using DnDGen.CharacterGen.CharacterClasses.Randomizers.Levels;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Races.Randomizers;
using DnDGen.CharacterGen.Races.Randomizers.BaseRaces;
using DnDGen.CharacterGen.Races.Randomizers.Metaraces;
using DnDGen.CharacterGen.Selectors;
using DnDGen.CharacterGen.Tables;
using DnDGen.CharacterGen.Verifiers;
using DnDGen.Infrastructure.Selectors.Collections;
using DnDGen.Infrastructure.Selectors.Percentiles;
using Moq;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Unit.Verifiers
{
    [TestFixture]
    public class RandomizerVerifierTests
    {
        private IRandomizerVerifier verifier;
        private Mock<IAlignmentRandomizer> mockAlignmentRandomizer;
        private Mock<IClassNameRandomizer> mockClassNameRandomizer;
        private Mock<ILevelRandomizer> mockLevelRandomizer;
        private Mock<RaceRandomizer> mockBaseRaceRandomizer;
        private Mock<RaceRandomizer> mockMetaraceRandomizer;
        private Mock<IAdjustmentsSelector> mockAdjustmentsSelector;
        private Mock<ICollectionSelector> mockCollectionsSelector;
        private Mock<ISetLevelRandomizer> mockSetLevelRandomizer;
        private Mock<ISetClassNameRandomizer> mockSetClassNameRandomizer;

        private CharacterClassPrototype characterClass;
        private List<Alignment> alignments;
        private List<string> classNames;
        private List<int> levels;
        private List<string> baseRaces;
        private List<string> metaraces;
        private Dictionary<string, int> adjustments;
        private Alignment alignment;
        private RacePrototype race;
        private List<string> npcs;

        [SetUp]
        public void Setup()
        {
            mockAdjustmentsSelector = new Mock<IAdjustmentsSelector>();
            mockCollectionsSelector = new Mock<ICollectionSelector>();
            verifier = new RandomizerVerifier(mockAdjustmentsSelector.Object, mockCollectionsSelector.Object);
            mockAlignmentRandomizer = new Mock<IAlignmentRandomizer>();
            mockClassNameRandomizer = new Mock<IClassNameRandomizer>();
            mockSetClassNameRandomizer = new Mock<ISetClassNameRandomizer>();
            mockLevelRandomizer = new Mock<ILevelRandomizer>();
            mockSetLevelRandomizer = new Mock<ISetLevelRandomizer>();
            mockBaseRaceRandomizer = new Mock<RaceRandomizer>();
            mockMetaraceRandomizer = new Mock<RaceRandomizer>();

            alignments = [];
            characterClass = new CharacterClassPrototype();
            classNames = [];
            levels = [];
            baseRaces = [];
            metaraces = [];
            adjustments = [];
            alignment = new Alignment();
            race = new RacePrototype();
            npcs = [];

            alignment.Goodness = Guid.NewGuid().ToString();
            alignment.Lawfulness = Guid.NewGuid().ToString();

            mockAlignmentRandomizer.Setup(r => r.GetAllPossibleResults()).Returns(alignments);
            mockClassNameRandomizer.Setup(r => r.GetAllPossibleResults(It.IsAny<Alignment>())).Returns(classNames);
            mockLevelRandomizer.Setup(r => r.GetAllPossibleResults()).Returns(levels);
            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>())).Returns(baseRaces);
            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>())).Returns(metaraces);

            mockSetLevelRandomizer.SetupAllProperties();
            mockSetLevelRandomizer.Setup(r => r.GetAllPossibleResults()).Returns(() => [mockSetLevelRandomizer.Object.SetLevel]);

            mockSetClassNameRandomizer.SetupAllProperties();
            mockSetClassNameRandomizer.Setup(r => r.GetAllPossibleResults(It.IsAny<Alignment>())).Returns(() => [mockSetClassNameRandomizer.Object.SetClassName]);

            alignments.Add(alignment);

            characterClass.Level = 1;
            characterClass.Name = "class name";
            classNames.Add(characterClass.Name);
            levels.Add(characterClass.Level);
            npcs.Add("npc class name");

            race.BaseRace = "base race";
            race.Metarace = "metarace";
            baseRaces.Add(race.BaseRace);
            metaraces.Add(race.Metarace);

            adjustments[race.BaseRace] = 0;
            adjustments[race.Metarace] = 0;

            mockAdjustmentsSelector
                .Setup(p => p.SelectFrom(TableNameConstants.Set.Adjustments.LevelAdjustments, It.IsAny<string>()))
                .Returns((string table, string name) => adjustments[name]);
            mockAdjustmentsSelector.Setup(p => p.SelectAllFrom(TableNameConstants.Set.Adjustments.LevelAdjustments)).Returns(adjustments);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, GroupConstants.NPCs)).Returns(npcs);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, alignment.Full)).Returns(classNames);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, alignment.Full)).Returns(baseRaces);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, characterClass.Name)).Returns(baseRaces);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, alignment.Full)).Returns(metaraces);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, characterClass.Name)).Returns(metaraces);
        }

        [Test]
        public void RandomizersVerifiedIfAllRandomizersAreCompatible()
        {
            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersNotVerifiedIfNoAlignments()
        {
            alignments.Clear();
            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersNotVerifiedIfNoClassNamesForAnyAlignment()
        {
            classNames.Clear();
            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersVerifiedIfAtLeastOneClassNameForAnAlignment()
        {
            alignments.Add(new Alignment { Lawfulness = Guid.NewGuid().ToString(), Goodness = Guid.NewGuid().ToString() });
            alignments.Add(new Alignment { Lawfulness = Guid.NewGuid().ToString(), Goodness = Guid.NewGuid().ToString() });

            mockClassNameRandomizer.Setup(r => r.GetAllPossibleResults(alignments[0])).Returns(classNames);
            mockClassNameRandomizer.Setup(r => r.GetAllPossibleResults(alignments[1])).Returns(Enumerable.Empty<string>());
            mockClassNameRandomizer.Setup(r => r.GetAllPossibleResults(alignments[2])).Returns(Enumerable.Empty<string>());

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        [Ignore("No levels will never be a valid use case")]
        public void RandomizersNotVerifiedIfNoLevels()
        {
            levels.Clear();
            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersNotVerifiedIfNoBaseRacesForAnyCharacterClass()
        {
            baseRaces.Clear();

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersVerifiedIfAtLeastOneBaseRaceForACharacterClass()
        {
            classNames.Add("second class name");
            classNames.Add("third class name");

            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[0]))).Returns(baseRaces);
            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[1]))).Returns(Enumerable.Empty<string>());
            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[2]))).Returns(Enumerable.Empty<string>());

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersNotVerifiedIfNoMetaracesForAnyCharacterClass()
        {
            metaraces.Clear();

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersVerifiedIfAtLeastOneMetaraceForACharacterClass()
        {
            classNames.Add("second class name");
            classNames.Add("third class name");

            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[0]))).Returns(metaraces);
            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[1]))).Returns(Enumerable.Empty<string>());
            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[2]))).Returns(Enumerable.Empty<string>());

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersNotVerifiedIfLevelAdjustmentsInvalid()
        {
            adjustments[baseRaces[0]] = 8;
            adjustments[metaraces[0]] = 8;
            levels.Clear();
            levels.Add(15);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersVerifiedIfOneLevelAdjustmentIsAllowed()
        {
            baseRaces.Add("other base race");
            metaraces.Add("other metarace");

            adjustments[baseRaces[0]] = 8;
            adjustments[metaraces[0]] = 8;
            adjustments[baseRaces[1]] = 0;
            adjustments[metaraces[1]] = 0;

            levels.Clear();
            levels.Add(15);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentNotVerifiedIfNoClassNamesForAnyAlignment()
        {
            classNames.Clear();

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentVerifiedIfAtLeastOneClassNameForAnAlignment()
        {
            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        [Ignore("No levels will never be a valid use case")]
        public void AlignmentNotVerifiedIfNoLevels()
        {
            levels.Clear();

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentNotVerifiedIfNoBaseRacesForAnyCharacterClass()
        {
            baseRaces.Clear();

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentVerifiedIfAtLeastOneBaseRaceForACharacterClass()
        {
            classNames.Add("second class name");
            classNames.Add("third class name");

            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[0]))).Returns(baseRaces);
            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[1]))).Returns([]);
            mockBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[2]))).Returns([]);

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentNotVerifiedIfNoMetaracesForAnyCharacterClass()
        {
            metaraces.Clear();

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentVerifiedIfAtLeastOneMetaraceForACharacterClass()
        {
            classNames.Add("second class name");
            classNames.Add("third class name");

            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[0]))).Returns(metaraces);
            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[1]))).Returns([]);
            mockMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.Is<CharacterClassPrototype>(p => p.Name == classNames[2]))).Returns([]);

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentNotVerifiedIfLevelAdjustmentsInvalid()
        {
            adjustments[baseRaces[0]] = 8;
            adjustments[metaraces[0]] = 8;

            levels.Clear();
            levels.Add(15);

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentVerifiedIfOneLevelAdjustmentIsAllowed()
        {
            baseRaces.Add("other base race");
            metaraces.Add("other metarace");

            adjustments[baseRaces[0]] = 8;
            adjustments[metaraces[0]] = 8;
            adjustments[baseRaces[1]] = 0;
            adjustments[metaraces[1]] = 0;

            levels.Clear();
            levels.Add(15);

            var verified = verifier.VerifyAlignmentCompatibility(alignments[0], mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void CharacterClassNotVerifiedIfNoBaseRacesForAnyCharacterClass()
        {
            baseRaces.Clear();

            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void CharacterClassVerifiedIfAtLeastOneBaseRaceForACharacterClass()
        {
            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void CharacterClassNotVerifiedIfNoMetaracesForAnyCharacterClass()
        {
            metaraces.Clear();
            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void CharacterClassVerifiedIfAtLeastOneMetaraceForACharacterClass()
        {
            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void CharacterClassNotVerifiedIfLevelAdjustmentsInvalid()
        {
            adjustments[baseRaces[0]] = 8;
            adjustments[metaraces[0]] = 8;

            characterClass.Level = 15;

            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void CharacterClassVerifiedIfOneLevelAdjustmentIsAllowed()
        {
            baseRaces.Add("other base race");
            metaraces.Add("other metarace");

            adjustments[baseRaces[0]] = 8;
            adjustments[metaraces[0]] = 8;
            adjustments[baseRaces[1]] = 0;
            adjustments[metaraces[1]] = 1;

            characterClass.Level = 15;

            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RaceNotVerifiedIfLevelAdjustmentsInvalid()
        {
            adjustments[race.BaseRace] = 8;
            adjustments[race.Metarace] = 8;

            characterClass.Level = 15;

            var verified = verifier.VerifyRaceCompatibility(alignment, characterClass, race);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RaceVerifiedIfLevelAdjustmentIsAllowed()
        {
            adjustments[race.BaseRace] = 7;
            adjustments[race.Metarace] = 8;

            characterClass.Level = 15;

            var verified = verifier.VerifyRaceCompatibility(alignment, characterClass, race);
            Assert.That(verified, Is.True);
        }

        private Mock<ISetBaseRaceRandomizer> SetUpSetBaseRaceRandomizer(string setBaseRace)
        {
            var mockSetBaseRaceRandomizer = new Mock<ISetBaseRaceRandomizer>();
            mockSetBaseRaceRandomizer.SetupGet(r => r.SetBaseRace).Returns(setBaseRace);
            mockSetBaseRaceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>())).Returns([setBaseRace]);
            return mockSetBaseRaceRandomizer;
        }

        private Mock<ISetMetaraceRandomizer> SetUpSetMetaraceRandomizer(string setMetarace)
        {
            var mockSetMetaraceRandomizer = new Mock<ISetMetaraceRandomizer>();
            mockSetMetaraceRandomizer.SetupGet(r => r.SetMetarace).Returns(setMetarace);
            mockSetMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>())).Returns([setMetarace]);
            return mockSetMetaraceRandomizer;
        }

        private Mock<IForcableMetaraceRandomizer> SetUpForcableMetaraceRandomizer(bool forceMetarace)
        {
            var mockForcableMetaraceRandomizer = new Mock<IForcableMetaraceRandomizer>();
            mockForcableMetaraceRandomizer.SetupGet(r => r.ForceMetarace).Returns(forceMetarace);
            mockForcableMetaraceRandomizer.Setup(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>())).Returns(metaraces);
            return mockForcableMetaraceRandomizer;
        }

        private MonsterBaseRaceRandomizer GetMonsterBaseRaceRandomizerOffering(string monsterBaseRace)
        {
            var tableName = string.Format(TableNameConstants.Formattable.Percentile.GOODNESSCLASSBaseRaces, alignment.Goodness, characterClass.Name);
            var mockPercentileSelector = new Mock<IPercentileSelector>();
            mockPercentileSelector.Setup(s => s.SelectAllFrom(Config.Name, tableName)).Returns([monsterBaseRace]);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, GroupConstants.Monsters)).Returns([monsterBaseRace]);

            var monsterBaseRaceRandomizer = new MonsterBaseRaceRandomizer(mockPercentileSelector.Object, mockCollectionsSelector.Object);
            Assert.That(monsterBaseRaceRandomizer.GetAllPossible(alignment, characterClass), Is.EqualTo(new[] { monsterBaseRace }), "Monster base race randomizer setup");

            return monsterBaseRaceRandomizer;
        }

        [Test]
        public void RandomizersNotVerifiedIfSetBaseRaceNotAllowedForAlignment()
        {
            var mockSetBaseRaceRandomizer = SetUpSetBaseRaceRandomizer("other base race");

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockSetBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
            mockSetBaseRaceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
            mockMetaraceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
        }

        [Test]
        public void AlignmentNotVerifiedIfSetBaseRaceNotAllowedForAlignment()
        {
            var mockSetBaseRaceRandomizer = SetUpSetBaseRaceRandomizer("other base race");

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockSetBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
            mockSetBaseRaceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
            mockMetaraceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
        }

        [Test]
        public void RandomizersVerifiedIfSetBaseRaceAllowedForAlignment()
        {
            var mockSetBaseRaceRandomizer = SetUpSetBaseRaceRandomizer(race.BaseRace);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockSetBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentVerifiedIfSetBaseRaceAllowedForAlignment()
        {
            var mockSetBaseRaceRandomizer = SetUpSetBaseRaceRandomizer(race.BaseRace);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockSetBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersNotVerifiedIfSetMetaraceNotAllowedForAlignment()
        {
            var mockSetMetaraceRandomizer = SetUpSetMetaraceRandomizer("other metarace");

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockSetMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
            mockSetMetaraceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
            mockBaseRaceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
        }

        [Test]
        public void AlignmentNotVerifiedIfSetMetaraceNotAllowedForAlignment()
        {
            var mockSetMetaraceRandomizer = SetUpSetMetaraceRandomizer("other metarace");

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockSetMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
            mockSetMetaraceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
            mockBaseRaceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
        }

        [Test]
        public void RandomizersVerifiedIfSetMetaraceAllowedForAlignment()
        {
            var mockSetMetaraceRandomizer = SetUpSetMetaraceRandomizer(race.Metarace);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockSetMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentVerifiedIfSetMetaraceAllowedForAlignment()
        {
            var mockSetMetaraceRandomizer = SetUpSetMetaraceRandomizer(race.Metarace);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockSetMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersNotVerifiedIfAllClassesAreNPCsAndMetaraceIsForced()
        {
            npcs.Add(characterClass.Name);
            var mockForcableMetaraceRandomizer = SetUpForcableMetaraceRandomizer(true);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockForcableMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentNotVerifiedIfAllClassesAreNPCsAndMetaraceIsForced()
        {
            npcs.Add(characterClass.Name);
            var mockForcableMetaraceRandomizer = SetUpForcableMetaraceRandomizer(true);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockForcableMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersVerifiedIfAllClassesAreNPCsAndMetaraceIsNotForced()
        {
            npcs.Add(characterClass.Name);
            var mockForcableMetaraceRandomizer = SetUpForcableMetaraceRandomizer(false);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockForcableMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentVerifiedIfAllClassesAreNPCsAndMetaraceIsNotForced()
        {
            npcs.Add(characterClass.Name);
            var mockForcableMetaraceRandomizer = SetUpForcableMetaraceRandomizer(false);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockForcableMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersVerifiedIfSomeClassesArePlayerClassesAndMetaraceIsForced()
        {
            classNames.Add(npcs[0]);
            var mockForcableMetaraceRandomizer = SetUpForcableMetaraceRandomizer(true);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockForcableMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentVerifiedIfSomeClassesArePlayerClassesAndMetaraceIsForced()
        {
            classNames.Add(npcs[0]);
            var mockForcableMetaraceRandomizer = SetUpForcableMetaraceRandomizer(true);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockForcableMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void RandomizersNotVerifiedIfAllClassesAreNPCsAndBaseRacesAreMonsters()
        {
            npcs.Add(characterClass.Name);
            var monsterBaseRaceRandomizer = GetMonsterBaseRaceRandomizerOffering(race.BaseRace);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, monsterBaseRaceRandomizer, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void AlignmentNotVerifiedIfAllClassesAreNPCsAndBaseRacesAreMonsters()
        {
            npcs.Add(characterClass.Name);
            var monsterBaseRaceRandomizer = GetMonsterBaseRaceRandomizerOffering(race.BaseRace);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, monsterBaseRaceRandomizer, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RandomizersVerifiedIfSomeClassesArePlayerClassesAndBaseRacesAreMonsters()
        {
            classNames.Add(npcs[0]);
            var monsterBaseRaceRandomizer = GetMonsterBaseRaceRandomizerOffering(race.BaseRace);

            var verified = verifier.VerifyCompatibility(mockAlignmentRandomizer.Object, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, monsterBaseRaceRandomizer, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void AlignmentVerifiedIfSomeClassesArePlayerClassesAndBaseRacesAreMonsters()
        {
            classNames.Add(npcs[0]);
            var monsterBaseRaceRandomizer = GetMonsterBaseRaceRandomizerOffering(race.BaseRace);

            var verified = verifier.VerifyAlignmentCompatibility(alignment, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, monsterBaseRaceRandomizer, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
        }

        [Test]
        public void CharacterClassNotVerifiedIfClassNotAllowedForAlignment()
        {
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, alignment.Full))
                .Returns(["other class name"]);

            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.False);
            mockBaseRaceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
            mockMetaraceRandomizer.Verify(r => r.GetAllPossible(It.IsAny<Alignment>(), It.IsAny<CharacterClassPrototype>()), Times.Never);
        }

        [Test]
        public void CharacterClassVerifiedIfNoMetaraceIsAllowed()
        {
            metaraces.Add(RaceConstants.Metaraces.None);
            adjustments[RaceConstants.Metaraces.None] = 0;

            var verified = verifier.VerifyCharacterClassCompatibility(alignment, characterClass, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(verified, Is.True);
            mockAdjustmentsSelector.Verify(s => s.SelectFrom(TableNameConstants.Set.Adjustments.LevelAdjustments, RaceConstants.Metaraces.None), Times.Once);
            mockAdjustmentsSelector.Verify(s => s.SelectFrom(TableNameConstants.Set.Adjustments.LevelAdjustments, race.Metarace), Times.Never);
        }

        [Test]
        public void RaceNotVerifiedIfBaseRaceNotAllowedForAlignment()
        {
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, alignment.Full))
                .Returns(["other base race"]);

            var verified = verifier.VerifyRaceCompatibility(alignment, characterClass, race);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RaceNotVerifiedIfBaseRaceNotAllowedForCharacterClass()
        {
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, characterClass.Name))
                .Returns(["other base race"]);

            var verified = verifier.VerifyRaceCompatibility(alignment, characterClass, race);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RaceNotVerifiedIfMetaraceNotAllowedForAlignment()
        {
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, alignment.Full))
                .Returns(["other metarace"]);

            var verified = verifier.VerifyRaceCompatibility(alignment, characterClass, race);
            Assert.That(verified, Is.False);
        }

        [Test]
        public void RaceNotVerifiedIfMetaraceNotAllowedForCharacterClass()
        {
            mockCollectionsSelector
                .Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, characterClass.Name))
                .Returns(["other metarace"]);

            var verified = verifier.VerifyRaceCompatibility(alignment, characterClass, race);
            Assert.That(verified, Is.False);
        }

        private Alignment AddIncompatibleAlignment(string full)
        {
            var incompatible = new Alignment(full);
            alignments.Add(incompatible);
            mockClassNameRandomizer.Setup(r => r.GetAllPossibleResults(incompatible)).Returns([]);
            return incompatible;
        }

        private Alignment AddCompatibleAlignment(string full)
        {
            var compatible = new Alignment(full);
            alignments.Add(compatible);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassNameGroups, compatible.Full)).Returns(classNames);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, compatible.Full)).Returns(baseRaces);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, compatible.Full)).Returns(metaraces);
            return compatible;
        }

        [Test]
        public void FilterAlignments_ReturnsNoAlignments_WhenNoneAreCompatible()
        {
            alignments.Clear();
            AddIncompatibleAlignment(AlignmentConstants.LawfulGood);
            AddIncompatibleAlignment(AlignmentConstants.TrueNeutral);
            AddIncompatibleAlignment(AlignmentConstants.ChaoticEvil);

            var filtered = verifier.FilterAlignments(alignments, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(filtered, Is.Empty);
        }

        [Test]
        public void FilterAlignments_ReturnsTheOneCompatibleAlignment()
        {
            alignments.Clear();
            AddIncompatibleAlignment(AlignmentConstants.LawfulGood);
            var compatible = AddCompatibleAlignment(AlignmentConstants.TrueNeutral);
            AddIncompatibleAlignment(AlignmentConstants.ChaoticEvil);

            var filtered = verifier.FilterAlignments(alignments, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(filtered, Is.EqualTo(new[] { compatible }));
        }

        [Test]
        public void FilterAlignments_ReturnsEveryCompatibleAlignment()
        {
            alignments.Clear();
            var lawfulGood = AddCompatibleAlignment(AlignmentConstants.LawfulGood);
            AddIncompatibleAlignment(AlignmentConstants.TrueNeutral);
            var chaoticEvil = AddCompatibleAlignment(AlignmentConstants.ChaoticEvil);

            var filtered = verifier.FilterAlignments(alignments, mockClassNameRandomizer.Object, mockLevelRandomizer.Object, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(filtered, Is.EqualTo(new[] { lawfulGood, chaoticEvil }));
        }

        private CharacterClassPrototype AddCharacterClass(string name, bool compatible)
        {
            var prototype = new CharacterClassPrototype { Name = name, Level = 1 };
            if (compatible)
                classNames.Add(name);

            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.BaseRaceGroups, name)).Returns(baseRaces);
            mockCollectionsSelector.Setup(s => s.SelectFrom(Config.Name, TableNameConstants.Set.Collection.MetaraceGroups, name)).Returns(metaraces);
            return prototype;
        }

        [Test]
        public void FilterCharacterClasses_ReturnsNoClasses_WhenNoneAreCompatible()
        {
            classNames.Clear();
            var characterClasses = new[]
            {
                AddCharacterClass(CharacterClassConstants.Fighter, false),
                AddCharacterClass(CharacterClassConstants.Rogue, false),
                AddCharacterClass(CharacterClassConstants.Wizard, false),
            };

            var filtered = verifier.FilterCharacterClasses(characterClasses, alignment, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(filtered, Is.Empty);
        }

        [Test]
        public void FilterCharacterClasses_ReturnsTheOneCompatibleClass()
        {
            classNames.Clear();
            var rogue = AddCharacterClass(CharacterClassConstants.Rogue, true);
            var characterClasses = new[]
            {
                AddCharacterClass(CharacterClassConstants.Fighter, false),
                rogue,
                AddCharacterClass(CharacterClassConstants.Wizard, false),
            };

            var filtered = verifier.FilterCharacterClasses(characterClasses, alignment, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(filtered, Is.EqualTo(new[] { rogue }));
        }

        [Test]
        public void FilterCharacterClasses_ReturnsEveryCompatibleClass()
        {
            classNames.Clear();
            var fighter = AddCharacterClass(CharacterClassConstants.Fighter, true);
            var wizard = AddCharacterClass(CharacterClassConstants.Wizard, true);
            var characterClasses = new[]
            {
                fighter,
                AddCharacterClass(CharacterClassConstants.Rogue, false),
                wizard,
            };

            var filtered = verifier.FilterCharacterClasses(characterClasses, alignment, mockBaseRaceRandomizer.Object, mockMetaraceRandomizer.Object);
            Assert.That(filtered, Is.EqualTo(new[] { fighter, wizard }));
        }

        private RacePrototype AddBaseRace(string baseRace, bool compatible)
        {
            if (compatible)
                baseRaces.Add(baseRace);

            adjustments[baseRace] = 0;
            return new RacePrototype { BaseRace = baseRace, Metarace = race.Metarace };
        }

        [Test]
        public void FilterRaces_ReturnsNoRaces_WhenNoneAreCompatible()
        {
            baseRaces.Clear();
            var races = new[]
            {
                AddBaseRace(RaceConstants.BaseRaces.Human, false),
                AddBaseRace(RaceConstants.BaseRaces.HillDwarf, false),
                AddBaseRace(RaceConstants.BaseRaces.Orc, false),
            };

            var filtered = verifier.FilterRaces(races, alignment, characterClass);
            Assert.That(filtered, Is.Empty);
        }

        [Test]
        public void FilterRaces_ReturnsTheOneCompatibleRace()
        {
            baseRaces.Clear();
            var hillDwarf = AddBaseRace(RaceConstants.BaseRaces.HillDwarf, true);
            var races = new[]
            {
                AddBaseRace(RaceConstants.BaseRaces.Human, false),
                hillDwarf,
                AddBaseRace(RaceConstants.BaseRaces.Orc, false),
            };

            var filtered = verifier.FilterRaces(races, alignment, characterClass);
            Assert.That(filtered, Is.EqualTo(new[] { hillDwarf }));
        }

        [Test]
        public void FilterRaces_ReturnsEveryCompatibleRace()
        {
            baseRaces.Clear();
            var human = AddBaseRace(RaceConstants.BaseRaces.Human, true);
            var orc = AddBaseRace(RaceConstants.BaseRaces.Orc, true);
            var races = new[]
            {
                human,
                AddBaseRace(RaceConstants.BaseRaces.HillDwarf, false),
                orc,
            };

            var filtered = verifier.FilterRaces(races, alignment, characterClass);
            Assert.That(filtered, Is.EqualTo(new[] { human, orc }));
        }
    }
}