using DnDGen.CharacterGen.Abilities;
using DnDGen.CharacterGen.Selectors.Selections;
using DnDGen.CharacterGen.Skills;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Collections.Generic;

namespace DnDGen.CharacterGen.Tests.Unit.Selectors.Selections
{
    [TestFixture]
    public class RequiredSkillDataSelectionTests
    {
        private RequiredSkillDataSelection requiredSkillSelection;
        private List<Skill> otherSkills;
        private Ability baseStat;

        [SetUp]
        public void Setup()
        {
            requiredSkillSelection = new RequiredSkillDataSelection();
            otherSkills = [];
            baseStat = new Ability("stat name");
        }

        [Test]
        public void RequiredSkillInitialized()
        {
            Assert.That(requiredSkillSelection.Skill, Is.Empty);
            Assert.That(requiredSkillSelection.Focus, Is.Empty);
            Assert.That(requiredSkillSelection.Ranks, Is.EqualTo(0));
        }

        [Test]
        public void SectionCountIs3()
        {
            Assert.That(requiredSkillSelection.SectionCount, Is.EqualTo(3));
        }

        [Test]
        public void SeparatorIsHash()
        {
            Assert.That(requiredSkillSelection.Separator, Is.EqualTo('#'));
        }

        [Test]
        public void DelimiterIsPipe()
        {
            Assert.That(RequiredSkillDataSelection.Delimiter, Is.EqualTo('|'));
        }

        [TestCase("")]
        [TestCase("focus 1")]
        public void Map_FromString_ReturnsSelection(string focus)
        {
            var data = new string[requiredSkillSelection.SectionCount];
            data[DataIndexConstants.RequiredSkillData.SkillIndex] = "skill 1";
            data[DataIndexConstants.RequiredSkillData.FocusIndex] = focus;
            data[DataIndexConstants.RequiredSkillData.RanksIndex] = "2";

            var newSelection = RequiredSkillDataSelection.Map(data);
            Assert.That(newSelection.Skill, Is.EqualTo("skill 1"));
            Assert.That(newSelection.Focus, Is.EqualTo(focus));
            Assert.That(newSelection.Ranks, Is.EqualTo(2));
        }

        [TestCase("")]
        [TestCase("focus 1")]
        public void Map_FromSelection_ReturnsString(string focus)
        {
            var newSelection = new RequiredSkillDataSelection { Skill = "skill 1", Focus = focus, Ranks = 2 };

            var data = RequiredSkillDataSelection.Map(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "skill 1", focus, "2" }));
        }

        [Test]
        public void MapTo_ReturnsSelection()
        {
            var data = new string[requiredSkillSelection.SectionCount];
            data[DataIndexConstants.RequiredSkillData.SkillIndex] = "skill 1";
            data[DataIndexConstants.RequiredSkillData.FocusIndex] = "focus 1";
            data[DataIndexConstants.RequiredSkillData.RanksIndex] = "2";

            var newSelection = requiredSkillSelection.MapTo(data);
            Assert.That(newSelection.Skill, Is.EqualTo("skill 1"));
            Assert.That(newSelection.Focus, Is.EqualTo("focus 1"));
            Assert.That(newSelection.Ranks, Is.EqualTo(2));
        }

        [Test]
        public void MapFrom_ReturnsString()
        {
            var newSelection = new RequiredSkillDataSelection { Skill = "skill 1", Focus = "focus 1", Ranks = 2 };

            var data = requiredSkillSelection.MapFrom(newSelection);
            Assert.That(data, Is.EqualTo(new[] { "skill 1", "focus 1", "2" }));
        }

        [Test]
        public void RequirementMetIfOtherSkillsContainSkillName()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));

            requiredSkillSelection.Skill = "skill 2";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.True);
        }

        private Skill CreateClassSkill(string skillName, string focus = "")
        {
            var skill = new Skill(skillName, baseStat, int.MaxValue, focus);
            skill.ClassSkill = true;

            return skill;
        }

        [Test]
        public void RequirementNotMetIfOtherSkillDoNotContainSkillName()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));

            requiredSkillSelection.Skill = "skill 3";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementNotMetIfOtherSkillsContainSkillNameAndNoRequiredFocus()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2", "focus"));

            requiredSkillSelection.Skill = "skill 2";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementMetIfOtherSkillsContainSkillNameAndRequiredFocusIsOnSkill()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2", "focus"));

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Focus = "focus";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementNotMetIfOtherSkillsContainSkillNameButNotRequiredFocus()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Focus = "focus";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementNotMetIfOtherSkillsContainSkillNameAndRequiredFocusIsNotOnMatchingSkill()
        {
            otherSkills.Add(CreateClassSkill("skill 1", "focus"));
            otherSkills.Add(CreateClassSkill("skill 2"));

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Focus = "focus";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementNotMetIfOtherSkillsContainSkillNameAndRequiredFocusDoesNotMatch()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2", "other focus"));

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Focus = "focus";

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementMetIfSufficientRanks()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));
            otherSkills[1].Ranks = 1;

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Ranks = 1;

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementNotMetIfInsufficientRanks()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));
            otherSkills[0].Ranks = 2;
            otherSkills[1].Ranks = 1;

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Ranks = 2;

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementMetIfSufficientRanksWithFocus()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2", "focus"));
            otherSkills[1].Ranks = 1;

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Focus = "focus";
            requiredSkillSelection.Ranks = 1;

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementNotMetIfInsufficientRanksWithFocus()
        {
            otherSkills.Add(CreateClassSkill("skill 1", "focus"));
            otherSkills.Add(CreateClassSkill("skill 2", "focus"));
            otherSkills[0].Ranks = 2;
            otherSkills[1].Ranks = 1;

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Focus = "focus";
            requiredSkillSelection.Ranks = 2;

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }

        [Test]
        public void RequirementMetIfSufficientRanksAsCrossClass()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));
            otherSkills[1].Ranks = 2;
            otherSkills[1].ClassSkill = false;

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Ranks = 1;

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.True);
        }

        [Test]
        public void RequirementNotMetIfInsufficientRanksAsCrossClass()
        {
            otherSkills.Add(CreateClassSkill("skill 1"));
            otherSkills.Add(CreateClassSkill("skill 2"));
            otherSkills[0].Ranks = 2;
            otherSkills[1].Ranks = 1;
            otherSkills[1].ClassSkill = false;

            requiredSkillSelection.Skill = "skill 2";
            requiredSkillSelection.Ranks = 1;

            var met = requiredSkillSelection.RequirementMet(otherSkills);
            Assert.That(met, Is.False);
        }
    }
}
