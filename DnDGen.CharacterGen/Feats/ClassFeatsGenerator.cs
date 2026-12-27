using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Alignments;
using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Races;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Feats
{
    internal class ClassFeatsGenerator : IClassFeatsGenerator
    {
        private const string TurnedUndead = "Undead";
        private const string RebukedUndead = "Rebuke undead";

        private static readonly Dictionary<string, int> RequiredPerformRanks = new()
        {
            [FeatConstants.Countersong] = 3,
            [FeatConstants.Fascinate] = 3,
            [FeatConstants.InspireCourage] = 3,
            [FeatConstants.InspireCompetence] = 6,
            [FeatConstants.Suggestion] = 9,
            [FeatConstants.InspireGreatness] = 12,
            [FeatConstants.SongOfFreedom] = 15,
            [FeatConstants.InspireHeroics] = 18,
            [FeatConstants.MassSuggestion] = 21,
        };

        private readonly ICollectionDataSelector<CharacterClassFeatDataSelection> classFeatDataSelector;
        private readonly IFeatFocusGenerator featFocusGenerator;
        private readonly ICollectionSelector collectionsSelector;

        public ClassFeatsGenerator(ICollectionDataSelector<CharacterClassFeatDataSelection> classFeatDataSelector, IFeatFocusGenerator featFocusGenerator, ICollectionSelector collectionsSelector)
        {
            this.classFeatDataSelector = classFeatDataSelector;
            this.featFocusGenerator = featFocusGenerator;
            this.collectionsSelector = collectionsSelector;
        }

        public IEnumerable<Feat> GenerateWith(Alignment alignment, CharacterClass characterClass, Race race, Dictionary<string, Ability> abilities, IEnumerable<Feat> racialFeats, IEnumerable<Skill> skills)
        {
            var characterClassFeatSelections = classFeatDataSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassFeatData, characterClass.Name);
            var classFeats = GetClassFeats(characterClassFeatSelections, race, racialFeats, abilities, characterClass, skills);

            var specialistSelections = Enumerable.Empty<CharacterClassFeatDataSelection>();
            foreach (var specialistField in characterClass.SpecialistFields)
            {
                var specialistFeatSelections = classFeatDataSelector.SelectFrom(Config.Name, TableNameConstants.Set.Collection.ClassFeatData, specialistField);
                specialistSelections = specialistSelections.Union(specialistFeatSelections);
            }

            var earnedFeats = classFeats.Union(racialFeats);
            var specialistFeats = GetClassFeats(specialistSelections, race, earnedFeats, abilities, characterClass, skills);
            classFeats = classFeats.Union(specialistFeats);

            if (characterClass.Name == CharacterClassConstants.Ranger)
                return ImproveFavoredEnemyStrength(classFeats);

            if (characterClass.Name == CharacterClassConstants.Cleric)
                return SetSpontaneousCasting(classFeats, alignment);

            return classFeats;
        }

        private IEnumerable<Feat> GetClassFeats(IEnumerable<CharacterClassFeatDataSelection> classFeatSelections, Race race, IEnumerable<Feat> earnedFeat, Dictionary<string, Ability> stats, CharacterClass characterClass, IEnumerable<Skill> skills)
        {
            var classFeats = new List<Feat>();

            foreach (var classFeatSelection in classFeatSelections)
            {
                if (classFeatSelection.RequirementsMet(characterClass, race, earnedFeat) == false)
                    continue;

                if (HasPerformRanksFor(classFeatSelection.Feat, skills) == false)
                    continue;

                var focus = classFeatSelection.FocusType;

                if (classFeatSelection.AllowFocusOfAll)
                    focus = featFocusGenerator.GenerateAllowingFocusOfAllFrom(classFeatSelection.Feat, classFeatSelection.FocusType, skills, classFeatSelection.RequiredFeats, earnedFeat, characterClass);
                else
                    focus = featFocusGenerator.GenerateFrom(classFeatSelection.Feat, classFeatSelection.FocusType, skills, classFeatSelection.RequiredFeats, earnedFeat, characterClass);

                var classFeat = BuildFeatFrom(classFeatSelection, focus, earnedFeat, stats, characterClass, skills);
                classFeats.Add(classFeat);

                earnedFeat = earnedFeat.Union(classFeats);
            }

            return classFeats;
        }

        private static bool HasPerformRanksFor(string feat, IEnumerable<Skill> skills)
        {
            if (!RequiredPerformRanks.TryGetValue(feat, out var requiredRanks))
                return true;

            var performSkills = skills.Where(s => s.Name == SkillConstants.Perform);
            return performSkills.Any(s => s.EffectiveRanks >= requiredRanks);
        }

        private Feat BuildFeatFrom(CharacterClassFeatDataSelection selection, string focus, IEnumerable<Feat> earnedFeat, Dictionary<string, Ability> stats, CharacterClass characterClass, IEnumerable<Skill> skills)
        {
            var feat = new Feat();
            feat.Name = selection.Feat;

            if (string.IsNullOrEmpty(focus) == false)
                feat.Foci = feat.Foci.Union(new[] { focus });

            feat.Frequency = selection.Frequency;
            feat.Power = selection.Power;

            if (string.IsNullOrEmpty(selection.FrequencyQuantityAbility) == false)
                feat.Frequency.Quantity += stats[selection.FrequencyQuantityAbility].Bonus;

            if (feat.Frequency.Quantity < 0)
                feat.Frequency.Quantity = 0;

            return feat;
        }

        private IEnumerable<Feat> SetSpontaneousCasting(IEnumerable<Feat> classFeats, Alignment alignment)
        {
            var spells = GetSpontaneousSpells(alignment);
            var spontaneousCasting = classFeats.Where(f => f.Name == FeatConstants.SpontaneousCasting);

            foreach (var feat in spontaneousCasting)
                feat.Foci = [spells];

            if (spells != FeatConstants.Foci.InflictSpells)
                return classFeats;

            var turnUndead = classFeats.Where(f => f.Name == FeatConstants.Turn && f.Foci.Contains(TurnedUndead));

            foreach (var feat in turnUndead)
                feat.Foci = [RebukedUndead];

            return classFeats;
        }

        private string GetSpontaneousSpells(Alignment alignment)
        {
            if (alignment.Goodness == AlignmentConstants.Good)
                return FeatConstants.Foci.CureSpells;

            if (alignment.Goodness == AlignmentConstants.Evil)
                return FeatConstants.Foci.InflictSpells;

            var options = new[] { FeatConstants.Foci.CureSpells, FeatConstants.Foci.InflictSpells };
            return collectionsSelector.SelectRandomFrom(options);
        }

        private IEnumerable<Feat> ImproveFavoredEnemyStrength(IEnumerable<Feat> classFeats)
        {
            var favoredEnemyFeats = classFeats.Where(f => f.Name == FeatConstants.FavoredEnemy);
            var favoredEnemyQuantity = favoredEnemyFeats.Count();
            var timesToImprove = favoredEnemyQuantity - 1;

            while (timesToImprove-- > 0)
            {
                var feat = collectionsSelector.SelectRandomFrom(favoredEnemyFeats);
                feat.Power += 2;
            }

            return classFeats;
        }
    }
}