﻿using DnDGen.CharacterGen.Tables;
using DnDGen.Infrastructure.Selectors.Collections;
using System;
using System.Collections.Generic;
using System.Linq;

namespace DnDGen.CharacterGen.Leaders.Selectors
{
    internal class LeadershipSelector : ILeadershipSelector
    {
        private readonly ICollectionTypeAndAmountSelector typeAndAmountSelector;

        public LeadershipSelector(ICollectionTypeAndAmountSelector typeAndAmountSelector)
        {
            this.typeAndAmountSelector = typeAndAmountSelector;
        }

        public int SelectCohortLevelFor(int leadershipScore)
        {
            var followers = GetFollowers(leadershipScore);
            return followers.GetValueOrDefault(GroupConstants.Cohort);
        }

        public FollowerQuantities SelectFollowerQuantitiesFor(int leadershipScore)
        {
            var followers = GetFollowers(leadershipScore);

            return new FollowerQuantities
            {
                Level1 = followers.GetValueOrDefault("1"),
                Level2 = followers.GetValueOrDefault("2"),
                Level3 = followers.GetValueOrDefault("3"),
                Level4 = followers.GetValueOrDefault("4"),
                Level5 = followers.GetValueOrDefault("5"),
                Level6 = followers.GetValueOrDefault("6"),
            };
        }

        private Dictionary<string, int> GetFollowers(int leadershipScore)
        {
            var followers = typeAndAmountSelector.SelectAllFrom(Config.Name, TableNameConstants.Set.Adjustments.Followers);
            var numericScores = followers.Keys.Select(k => Convert.ToInt32(k));

            if (leadershipScore < numericScores.Min())
                return [];

            var score = Math.Min(leadershipScore, numericScores.Max());
            return followers[score.ToString()].ToDictionary(f => f.Type, f => f.Amount);
        }
    }
}
