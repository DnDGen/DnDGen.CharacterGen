using DnDGen.CharacterGen.Tables;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Unit.Tables
{
    [TestFixture]
    public class TableNameConstantsTests
    {
        [TestCase(TableNameConstants.Set.Adjustments.AbilityAdjustments, "AbilityAdjustments")]
        [TestCase(TableNameConstants.Set.Adjustments.AerialSpeeds, "AerialSpeeds")]
        [TestCase(TableNameConstants.Set.Adjustments.Ages, "Ages")]
        [TestCase(TableNameConstants.Set.Adjustments.ArcaneSpellFailures, "ArcaneSpellFailures")]
        [TestCase(TableNameConstants.Set.Adjustments.ChallengeRatings, "ChallengeRatings")]
        [TestCase(TableNameConstants.Set.Adjustments.PCChallengeRatingAdjustments, "PCChallengeRatingAdjustments")]
        [TestCase(TableNameConstants.Set.Adjustments.NPCChallengeRatingAdjustments, "NPCChallengeRatingAdjustments")]
        [TestCase(TableNameConstants.Set.Adjustments.ClassHitDice, "ClassHitDice")]
        [TestCase(TableNameConstants.Set.Adjustments.Followers, "Followers")]
        [TestCase(TableNameConstants.Set.Adjustments.Heights, "Heights")]
        [TestCase(TableNameConstants.Set.Adjustments.KnownSpells, "KnownSpells")]
        [TestCase(TableNameConstants.Set.Adjustments.LandSpeeds, "LandSpeeds")]
        [TestCase(TableNameConstants.Set.Adjustments.LeadershipModifiers, "LeadershipModifiers")]
        [TestCase(TableNameConstants.Set.Adjustments.LevelAdjustments, "LevelAdjustments")]
        [TestCase(TableNameConstants.Set.Adjustments.MonsterHitDice, "MonsterHitDice")]
        [TestCase(TableNameConstants.Set.Adjustments.ProhibitedFieldQuantities, "ProhibitedFieldQuantities")]
        [TestCase(TableNameConstants.Set.Adjustments.RacialBaseAttackAdjustments, "RacialBaseAttackAdjustments")]
        [TestCase(TableNameConstants.Set.Adjustments.SizeModifiers, "SizeModifiers")]
        [TestCase(TableNameConstants.Set.Adjustments.SkillPoints, "SkillPoints")]
        [TestCase(TableNameConstants.Set.Adjustments.SpecialistFieldQuantities, "SpecialistFieldQuantities")]
        [TestCase(TableNameConstants.Set.Adjustments.SpellsPerDay, "SpellsPerDay")]
        [TestCase(TableNameConstants.Set.Adjustments.SwimSpeeds, "SwimSpeeds")]
        [TestCase(TableNameConstants.Set.Adjustments.Weights, "Weights")]
        [TestCase(TableNameConstants.Set.Collection.AbilityGroups, "AbilityGroups")]
        [TestCase(TableNameConstants.Set.Collection.AbilityPriorities, "AbilityPriorities")]
        [TestCase(TableNameConstants.Set.Collection.AdditionalFeatData, "AdditionalFeatData")]
        [TestCase(TableNameConstants.Set.Collection.AerialManeuverability, "AerialManeuverability")]
        [TestCase(TableNameConstants.Set.Collection.AlignmentGroups, "AlignmentGroups")]
        [TestCase(TableNameConstants.Set.Collection.AnimalGroups, "AnimalGroups")]
        [TestCase(TableNameConstants.Set.Collection.ArmorClassModifiers, "ArmorClassModifiers")]
        [TestCase(TableNameConstants.Set.Collection.AutomaticLanguages, "AutomaticLanguages")]
        [TestCase(TableNameConstants.Set.Collection.BaseRaceGroups, "BaseRaceGroups")]
        [TestCase(TableNameConstants.Set.Collection.BonusLanguages, "BonusLanguages")]
        [TestCase(TableNameConstants.Set.Collection.ClassFeatData, "ClassFeatData")]
        [TestCase(TableNameConstants.Set.Collection.ClassNameGroups, "ClassNameGroups")]
        [TestCase(TableNameConstants.Set.Collection.ExperiencePointRolls, "ExperiencePointRolls")]
        [TestCase(TableNameConstants.Set.Collection.ClassSkills, "ClassSkills")]
        [TestCase(TableNameConstants.Set.Collection.DragonSpecies, "DragonSpecies")]
        [TestCase(TableNameConstants.Set.Collection.FeatGroups, "FeatGroups")]
        [TestCase(TableNameConstants.Set.Collection.FeatFoci, "FeatFoci")]
        [TestCase(TableNameConstants.Set.Collection.HeightRolls, "HeightRolls")]
        [TestCase(TableNameConstants.Set.Collection.ItemGroups, "ItemGroups")]
        [TestCase(TableNameConstants.Set.Collection.MaximumAgeRolls, "MaximumAgeRolls")]
        [TestCase(TableNameConstants.Set.Collection.MetaraceGroups, "MetaraceGroups")]
        [TestCase(TableNameConstants.Set.Collection.ProhibitedFields, "ProhibitedFields")]
        [TestCase(TableNameConstants.Set.Collection.RacialFeatData, "RacialFeatData")]
        [TestCase(TableNameConstants.Set.Collection.SkillData, "SkillData")]
        [TestCase(TableNameConstants.Set.Collection.SkillGroups, "SkillGroups")]
        [TestCase(TableNameConstants.Set.Collection.SkillSynergy, "SkillSynergy")]
        [TestCase(TableNameConstants.Set.Collection.SpecialistFields, "SpecialistFields")]
        [TestCase(TableNameConstants.Set.Collection.WeightRolls, "WeightRolls")]
        [TestCase(TableNameConstants.Set.Percentile.AlignmentGoodness, "AlignmentGoodness")]
        [TestCase(TableNameConstants.Set.Percentile.AlignmentLawfulness, "AlignmentLawfulness")]
        [TestCase(TableNameConstants.Set.Percentile.LeadershipMovement, "LeadershipMovement")]
        [TestCase(TableNameConstants.Set.Percentile.Reputation, "Reputation")]
        [TestCase(TableNameConstants.Set.Percentile.Traits, "Traits")]
        [TestCase(TableNameConstants.Set.TrueOrFalse.AssignPointToCrossClassSkill, "AssignPointToCrossClassSkill")]
        [TestCase(TableNameConstants.Set.TrueOrFalse.AttractCohortOfDifferentAlignment, "AttractCohortOfDifferentAlignment")]
        [TestCase(TableNameConstants.Set.TrueOrFalse.IncreaseFirstPriorityAbility, "IncreaseFirstPriorityAbility")]
        [TestCase(TableNameConstants.Set.TrueOrFalse.KilledCohort, "KilledCohort")]
        [TestCase(TableNameConstants.Set.TrueOrFalse.KilledFollowers, "KilledFollowers")]
        [TestCase(TableNameConstants.Set.TrueOrFalse.Male, "Male")]
        [TestCase(TableNameConstants.Formattable.Collection.CLASSTYPEAgeRolls, "{0}AgeRolls")]
        [TestCase(TableNameConstants.Set.Collection.SpellLevels, "SpellLevels")]
        [TestCase(TableNameConstants.Formattable.Percentile.GOODNESSCharacterClasses, "{0}CharacterClasses")]
        [TestCase(TableNameConstants.Formattable.Percentile.GOODNESSCLASSBaseRaces, "{0}{1}BaseRaces")]
        [TestCase(TableNameConstants.Formattable.Percentile.GOODNESSCLASSMetaraces, "{0}{1}Metaraces")]
        [TestCase(TableNameConstants.Formattable.TrueOrFalse.CLASSHasSpecialistFields, "{0}HasSpecialistFields")]
        [TestCase(TableNameConstants.Formattable.TrueOrFalse.CLASSKnowsAdditionalSpells, "{0}KnowsAdditionalSpells")]
        public void TableNameConstant(string constant, string value)
        {
            Assert.That(constant, Is.EqualTo(value));
        }

        [Test]
        public void TableNameConstant_LevelXPower()
        {
            var tableName = TableNameConstants.Formattable.Percentile.LevelXPower(9266);
            Assert.That(tableName, Is.EqualTo("Level9266Power"));
        }
    }
}