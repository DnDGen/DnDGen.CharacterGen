using DnDGen.CharacterGen.CharacterClasses;
using DnDGen.CharacterGen.Magics;
using DnDGen.CharacterGen.Tables;
using NUnit.Framework;
using System.Linq;

namespace DnDGen.CharacterGen.Tests.Integration.Tables.Magics.Spells.Known
{
    [TestFixture]
    public class SpellLevelsTableTests : CollectionTests
    {
        protected override string tableName => TableNameConstants.Set.Collection.SpellLevels;

        [Test]
        public override void CollectionNames()
        {
            var classSpellLevels = new[]
            {
                (Focus: CharacterClassConstants.Adept, FirstLevel: 0, LevelCount: 6),
                (Focus: CharacterClassConstants.Bard, FirstLevel: 0, LevelCount: 7),
                (Focus: CharacterClassConstants.Cleric, FirstLevel: 0, LevelCount: 10),
                (Focus: CharacterClassConstants.Druid, FirstLevel: 0, LevelCount: 10),
                (Focus: CharacterClassConstants.Paladin, FirstLevel: 1, LevelCount: 4),
                (Focus: CharacterClassConstants.Ranger, FirstLevel: 1, LevelCount: 4),
                (Focus: CharacterClassConstants.Sorcerer, FirstLevel: 0, LevelCount: 10),
                (Focus: CharacterClassConstants.Wizard, FirstLevel: 0, LevelCount: 10),
            };
            var classCollections = classSpellLevels.SelectMany(c => Enumerable.Range(c.FirstLevel, c.LevelCount)
                .Select(level => $"{c.Focus}:{level}"));
            var specialistFields = new[]
            {
                CharacterClassConstants.Domains.Air,
                CharacterClassConstants.Domains.Animal,
                CharacterClassConstants.Domains.Chaos,
                CharacterClassConstants.Domains.Death,
                CharacterClassConstants.Domains.Destruction,
                CharacterClassConstants.Domains.Earth,
                CharacterClassConstants.Domains.Evil,
                CharacterClassConstants.Domains.Fire,
                CharacterClassConstants.Domains.Good,
                CharacterClassConstants.Domains.Healing,
                CharacterClassConstants.Domains.Knowledge,
                CharacterClassConstants.Domains.Law,
                CharacterClassConstants.Domains.Luck,
                CharacterClassConstants.Domains.Magic,
                CharacterClassConstants.Domains.Plant,
                CharacterClassConstants.Domains.Protection,
                CharacterClassConstants.Domains.Strength,
                CharacterClassConstants.Domains.Sun,
                CharacterClassConstants.Domains.Travel,
                CharacterClassConstants.Domains.Trickery,
                CharacterClassConstants.Domains.War,
                CharacterClassConstants.Domains.Water,
                CharacterClassConstants.Schools.Abjuration,
                CharacterClassConstants.Schools.Conjuration,
                CharacterClassConstants.Schools.Divination,
                CharacterClassConstants.Schools.Enchantment,
                CharacterClassConstants.Schools.Evocation,
                CharacterClassConstants.Schools.Illusion,
                CharacterClassConstants.Schools.Necromancy,
                CharacterClassConstants.Schools.Transmutation,
            };
            var specialistCollections = specialistFields.SelectMany(field => Enumerable.Range(0, 10)
                .Select(level => $"{field}:{level}"));

            AssertCollectionNames(classCollections.Concat(specialistCollections));
        }

        [TestCase(CharacterClassConstants.Adept + ":0",
            SpellConstants.CreateWater,
            SpellConstants.CureMinorWounds,
            SpellConstants.DetectMagic,
            SpellConstants.GhostSound,
            SpellConstants.Guidance,
            SpellConstants.Light,
            SpellConstants.Mending,
            SpellConstants.PurifyFoodAndDrink,
            SpellConstants.ReadMagic,
            SpellConstants.TouchOfFatigue)]

        [TestCase(CharacterClassConstants.Adept + ":1",
            SpellConstants.Bless,
            SpellConstants.BurningHands,
            SpellConstants.CauseFear,
            SpellConstants.Command,
            SpellConstants.ComprehendLanguages,
            SpellConstants.CureLightWounds,
            SpellConstants.DetectChaos,
            SpellConstants.DetectEvil,
            SpellConstants.DetectGood,
            SpellConstants.DetectLaw,
            SpellConstants.EndureElements,
            SpellConstants.ObscuringMist,
            SpellConstants.ProtectionFromChaos,
            SpellConstants.ProtectionFromEvil,
            SpellConstants.ProtectionFromGood,
            SpellConstants.ProtectionFromLaw,
            SpellConstants.Sleep)]

        [TestCase(CharacterClassConstants.Adept + ":2",
            SpellConstants.Aid,
            SpellConstants.AnimalTrance,
            SpellConstants.BearsEndurance,
            SpellConstants.BullsStrength,
            SpellConstants.CatsGrace,
            SpellConstants.CureModerateWounds,
            SpellConstants.Darkness,
            SpellConstants.DelayPoison,
            SpellConstants.Invisibility,
            SpellConstants.MirrorImage,
            SpellConstants.ResistEnergy,
            SpellConstants.ScorchingRay,
            SpellConstants.SeeInvisibility,
            SpellConstants.Web)]

        [TestCase(CharacterClassConstants.Adept + ":3",
            SpellConstants.AnimateDead,
            SpellConstants.BestowCurse,
            SpellConstants.Contagion,
            SpellConstants.ContinualFlame,
            SpellConstants.CureSeriousWounds,
            SpellConstants.Daylight,
            SpellConstants.DeeperDarkness,
            SpellConstants.LightningBolt,
            SpellConstants.NeutralizePoison,
            SpellConstants.RemoveCurse,
            SpellConstants.RemoveDisease,
            SpellConstants.Tongues)]

        [TestCase(CharacterClassConstants.Adept + ":4",
            SpellConstants.CureCriticalWounds,
            SpellConstants.MinorCreation,
            SpellConstants.Polymorph,
            SpellConstants.Restoration,
            SpellConstants.Stoneskin,
            SpellConstants.WallOfFire)]

        [TestCase(CharacterClassConstants.Adept + ":5",
            SpellConstants.BalefulPolymorph,
            SpellConstants.BreakEnchantment,
            SpellConstants.Commune,
            SpellConstants.Heal,
            SpellConstants.MajorCreation,
            SpellConstants.RaiseDead,
            SpellConstants.TrueSeeing,
            SpellConstants.WallOfStone)]

        [TestCase(CharacterClassConstants.Bard + ":0",
            SpellConstants.DancingLights,
            SpellConstants.Daze,
            SpellConstants.DetectMagic,
            SpellConstants.Flare,
            SpellConstants.GhostSound,
            SpellConstants.KnowDirection,
            SpellConstants.Light,
            SpellConstants.Lullaby,
            SpellConstants.MageHand,
            SpellConstants.Mending,
            SpellConstants.Message,
            SpellConstants.OpenClose,
            SpellConstants.Prestidigitation,
            SpellConstants.ReadMagic,
            SpellConstants.Resistance,
            SpellConstants.SummonInstrument)]

        [TestCase(CharacterClassConstants.Bard + ":1",
            SpellConstants.Alarm,
            SpellConstants.AnimateRope,
            SpellConstants.CauseFear,
            SpellConstants.CharmPerson,
            SpellConstants.ComprehendLanguages,
            SpellConstants.Confusion_Lesser,
            SpellConstants.CureLightWounds,
            SpellConstants.DetectSecretDoors,
            SpellConstants.DisguiseSelf,
            SpellConstants.Erase,
            SpellConstants.ExpeditiousRetreat,
            SpellConstants.FeatherFall,
            SpellConstants.Grease,
            SpellConstants.TashasHideousLaughter,
            SpellConstants.Hypnotism,
            SpellConstants.Identify,
            SpellConstants.MagicMouth,
            SpellConstants.NystulsMagicAura,
            SpellConstants.ObscureObject,
            SpellConstants.RemoveFear,
            SpellConstants.SilentImage,
            SpellConstants.Sleep,
            SpellConstants.SummonMonsterI,
            SpellConstants.UndetectableAlignment,
            SpellConstants.UnseenServant,
            SpellConstants.Ventriloquism)]

        [TestCase(CharacterClassConstants.Bard + ":2",
            SpellConstants.AlterSelf,
            SpellConstants.AnimalMessenger,
            SpellConstants.AnimalTrance,
            SpellConstants.BlindnessDeafness,
            SpellConstants.Blur,
            SpellConstants.CalmEmotions,
            SpellConstants.CatsGrace,
            SpellConstants.CureModerateWounds,
            SpellConstants.Darkness,
            SpellConstants.DazeMonster,
            SpellConstants.DelayPoison,
            SpellConstants.DetectThoughts,
            SpellConstants.EaglesSplendor,
            SpellConstants.Enthrall,
            SpellConstants.FoxsCunning,
            SpellConstants.Glitterdust,
            SpellConstants.Heroism,
            SpellConstants.HoldPerson,
            SpellConstants.HypnoticPattern,
            SpellConstants.Invisibility,
            SpellConstants.LocateObject,
            SpellConstants.MinorImage,
            SpellConstants.MirrorImage,
            SpellConstants.Misdirection,
            SpellConstants.Pyrotechnics,
            SpellConstants.Rage,
            SpellConstants.Scare,
            SpellConstants.Shatter,
            SpellConstants.Silence,
            SpellConstants.SoundBurst,
            SpellConstants.Suggestion,
            SpellConstants.SummonMonsterII,
            SpellConstants.SummonSwarm,
            SpellConstants.Tongues,
            SpellConstants.WhisperingWind)]

        [TestCase(CharacterClassConstants.Bard + ":3",
            SpellConstants.Blink,
            SpellConstants.CharmMonster,
            SpellConstants.ClairaudienceClairvoyance,
            SpellConstants.Confusion,
            SpellConstants.CrushingDespair,
            SpellConstants.CureSeriousWounds,
            SpellConstants.Daylight,
            SpellConstants.DeepSlumber,
            SpellConstants.DispelMagic,
            SpellConstants.Displacement,
            SpellConstants.Fear,
            SpellConstants.GaseousForm,
            SpellConstants.Geas_Lesser,
            SpellConstants.Glibness,
            SpellConstants.GoodHope,
            SpellConstants.Haste,
            SpellConstants.IllusoryScript,
            SpellConstants.InvisibilitySphere,
            SpellConstants.MajorImage,
            SpellConstants.PhantomSteed,
            SpellConstants.RemoveCurse,
            SpellConstants.Scrying,
            SpellConstants.SculptSound,
            SpellConstants.SecretPage,
            SpellConstants.SeeInvisibility,
            SpellConstants.SepiaSnakeSigil,
            SpellConstants.Slow,
            SpellConstants.SpeakWithAnimals,
            SpellConstants.SummonMonsterIII,
            SpellConstants.LeomundsTinyHut)]

        [TestCase(CharacterClassConstants.Bard + ":4",
            SpellConstants.BreakEnchantment,
            SpellConstants.CureCriticalWounds,
            SpellConstants.DetectScrying,
            SpellConstants.DimensionDoor,
            SpellConstants.DominatePerson,
            SpellConstants.FreedomOfMovement,
            SpellConstants.HallucinatoryTerrain,
            SpellConstants.HoldMonster,
            SpellConstants.Invisibility_Greater,
            SpellConstants.LegendLore,
            SpellConstants.LocateCreature,
            SpellConstants.ModifyMemory,
            SpellConstants.NeutralizePoison,
            SpellConstants.RainbowPattern,
            SpellConstants.RepelVermin,
            SpellConstants.LeomundsSecureShelter,
            SpellConstants.ShadowConjuration,
            SpellConstants.Shout,
            SpellConstants.SpeakWithPlants,
            SpellConstants.SummonMonsterIV,
            SpellConstants.ZoneOfSilence)]

        [TestCase(CharacterClassConstants.Bard + ":5",
            SpellConstants.CureLightWounds_Mass,
            SpellConstants.DispelMagic_Greater,
            SpellConstants.Dream,
            SpellConstants.FalseVision,
            SpellConstants.Heroism_Greater,
            SpellConstants.MindFog,
            SpellConstants.MirageArcana,
            SpellConstants.Mislead,
            SpellConstants.Nightmare,
            SpellConstants.PersistentImage,
            SpellConstants.Seeming,
            SpellConstants.ShadowEvocation,
            SpellConstants.ShadowWalk,
            SpellConstants.SongOfDiscord,
            SpellConstants.Suggestion_Mass,
            SpellConstants.SummonMonsterV)]

        [TestCase(CharacterClassConstants.Bard + ":6",
            SpellConstants.AnalyzeDweomer,
            SpellConstants.AnimateObjects,
            SpellConstants.CatsGrace_Mass,
            SpellConstants.CharmMonster_Mass,
            SpellConstants.CureModerateWounds_Mass,
            SpellConstants.EaglesSplendor_Mass,
            SpellConstants.Eyebite,
            SpellConstants.FindThePath,
            SpellConstants.FoxsCunning_Mass,
            SpellConstants.GeasQuest,
            SpellConstants.HeroesFeast,
            SpellConstants.OttosIrresistibleDance,
            SpellConstants.PermanentImage,
            SpellConstants.ProgrammedImage,
            SpellConstants.ProjectImage,
            SpellConstants.Scrying_Greater,
            SpellConstants.Shout_Greater,
            SpellConstants.SummonMonsterVI,
            SpellConstants.SympatheticVibration,
            SpellConstants.Veil)]

        [TestCase(CharacterClassConstants.Domains.Air + ":0")]

        [TestCase(CharacterClassConstants.Domains.Air + ":1", SpellConstants.ObscuringMist)]

        [TestCase(CharacterClassConstants.Domains.Air + ":2", SpellConstants.WindWall)]

        [TestCase(CharacterClassConstants.Domains.Air + ":3", SpellConstants.GaseousForm)]

        [TestCase(CharacterClassConstants.Domains.Air + ":4", SpellConstants.AirWalk)]

        [TestCase(CharacterClassConstants.Domains.Air + ":5", SpellConstants.ControlWinds)]

        [TestCase(CharacterClassConstants.Domains.Air + ":6", SpellConstants.ChainLightning)]

        [TestCase(CharacterClassConstants.Domains.Air + ":7", SpellConstants.ControlWeather)]

        [TestCase(CharacterClassConstants.Domains.Air + ":8", SpellConstants.Whirlwind)]

        [TestCase(CharacterClassConstants.Domains.Air + ":9", SpellConstants.ElementalSwarm)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":0")]

        [TestCase(CharacterClassConstants.Domains.Animal + ":1", SpellConstants.CalmAnimals)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":2", SpellConstants.HoldAnimal)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":3", SpellConstants.DominateAnimal)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":4", SpellConstants.SummonNaturesAllyIV)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":5", SpellConstants.CommuneWithNature)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":6", SpellConstants.AntilifeShell)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":7", SpellConstants.AnimalShapes)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":8", SpellConstants.SummonNaturesAllyVIII)]

        [TestCase(CharacterClassConstants.Domains.Animal + ":9", SpellConstants.Shapechange)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":0")]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":1", SpellConstants.ProtectionFromLaw)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":2", SpellConstants.Shatter)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":3", SpellConstants.MagicCircleAgainstLaw)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":4", SpellConstants.ChaosHammer)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":5", SpellConstants.DispelLaw)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":6", SpellConstants.AnimateObjects)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":7", SpellConstants.WordOfChaos)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":8", SpellConstants.CloakOfChaos)]

        [TestCase(CharacterClassConstants.Domains.Chaos + ":9", SpellConstants.SummonMonsterIX)]

        [TestCase(CharacterClassConstants.Cleric + ":0",
            SpellConstants.CreateWater,
            SpellConstants.InflictMinorWounds,
            SpellConstants.CureMinorWounds,
            SpellConstants.DetectMagic,
            SpellConstants.DetectPoison,
            SpellConstants.Guidance,
            SpellConstants.Light,
            SpellConstants.Mending,
            SpellConstants.PurifyFoodAndDrink,
            SpellConstants.ReadMagic,
            SpellConstants.Resistance,
            SpellConstants.Virtue)]

        [TestCase(CharacterClassConstants.Cleric + ":1",
            SpellConstants.Bane,
            SpellConstants.Bless,
            SpellConstants.BlessWater,
            SpellConstants.CauseFear,
            SpellConstants.Command,
            SpellConstants.ComprehendLanguages,
            SpellConstants.CureLightWounds,
            SpellConstants.InflictLightWounds,
            SpellConstants.CurseWater,
            SpellConstants.Deathwatch,
            SpellConstants.DetectChaos,
            SpellConstants.DetectEvil,
            SpellConstants.DetectGood,
            SpellConstants.DetectLaw,
            SpellConstants.DetectUndead,
            SpellConstants.DivineFavor,
            SpellConstants.Doom,
            SpellConstants.EndureElements,
            SpellConstants.EntropicShield,
            SpellConstants.HideFromUndead,
            SpellConstants.MagicStone,
            SpellConstants.MagicWeapon,
            SpellConstants.ObscuringMist,
            SpellConstants.ProtectionFromChaos,
            SpellConstants.ProtectionFromEvil,
            SpellConstants.ProtectionFromGood,
            SpellConstants.ProtectionFromLaw,
            SpellConstants.RemoveFear,
            SpellConstants.Sanctuary,
            SpellConstants.ShieldOfFaith,
            SpellConstants.SummonMonsterI)]

        [TestCase(CharacterClassConstants.Cleric + ":2",
            SpellConstants.Aid,
            SpellConstants.AlignWeapon,
            SpellConstants.Augury,
            SpellConstants.BearsEndurance,
            SpellConstants.BullsStrength,
            SpellConstants.CalmEmotions,
            SpellConstants.Consecrate,
            SpellConstants.CureModerateWounds,
            SpellConstants.InflictModerateWounds,
            SpellConstants.Darkness,
            SpellConstants.DeathKnell,
            SpellConstants.DelayPoison,
            SpellConstants.Desecrate,
            SpellConstants.EaglesSplendor,
            SpellConstants.Enthrall,
            SpellConstants.FindTraps,
            SpellConstants.GentleRepose,
            SpellConstants.HoldPerson,
            SpellConstants.MakeWhole,
            SpellConstants.OwlsWisdom,
            SpellConstants.RemoveParalysis,
            SpellConstants.ResistEnergy,
            SpellConstants.Restoration_Lesser,
            SpellConstants.Shatter,
            SpellConstants.ShieldOther,
            SpellConstants.Silence,
            SpellConstants.SoundBurst,
            SpellConstants.SpiritualWeapon,
            SpellConstants.Status,
            SpellConstants.SummonMonsterII,
            SpellConstants.UndetectableAlignment,
            SpellConstants.ZoneOfTruth)]

        [TestCase(CharacterClassConstants.Cleric + ":3",
            SpellConstants.AnimateDead,
            SpellConstants.BestowCurse,
            SpellConstants.BlindnessDeafness,
            SpellConstants.Contagion,
            SpellConstants.ContinualFlame,
            SpellConstants.CreateFoodAndWater,
            SpellConstants.CureSeriousWounds,
            SpellConstants.InflictSeriousWounds,
            SpellConstants.Daylight,
            SpellConstants.DeeperDarkness,
            SpellConstants.DispelMagic,
            SpellConstants.GlyphOfWarding,
            SpellConstants.HelpingHand,
            SpellConstants.InvisibilityPurge,
            SpellConstants.LocateObject,
            SpellConstants.MagicCircleAgainstChaos,
            SpellConstants.MagicCircleAgainstEvil,
            SpellConstants.MagicCircleAgainstGood,
            SpellConstants.MagicCircleAgainstLaw,
            SpellConstants.MagicVestment,
            SpellConstants.MeldIntoStone,
            SpellConstants.ObscureObject,
            SpellConstants.Prayer,
            SpellConstants.ProtectionFromEnergy,
            SpellConstants.RemoveBlindnessDeafness,
            SpellConstants.RemoveCurse,
            SpellConstants.RemoveDisease,
            SpellConstants.SearingLight,
            SpellConstants.SpeakWithDead,
            SpellConstants.StoneShape,
            SpellConstants.SummonMonsterIII,
            SpellConstants.WaterBreathing,
            SpellConstants.WaterWalk,
            SpellConstants.WindWall)]

        [TestCase(CharacterClassConstants.Cleric + ":4",
            SpellConstants.AirWalk,
            SpellConstants.ControlWater,
            SpellConstants.CureCriticalWounds,
            SpellConstants.InflictCriticalWounds,
            SpellConstants.DeathWard,
            SpellConstants.DimensionalAnchor,
            SpellConstants.DiscernLies,
            SpellConstants.Dismissal,
            SpellConstants.Divination,
            SpellConstants.DivinePower,
            SpellConstants.FreedomOfMovement,
            SpellConstants.GiantVermin,
            SpellConstants.ImbueWithSpellAbility,
            SpellConstants.MagicWeapon_Greater,
            SpellConstants.NeutralizePoison,
            SpellConstants.PlanarAlly_Lesser,
            SpellConstants.Poison,
            SpellConstants.RepelVermin,
            SpellConstants.Restoration,
            SpellConstants.Sending,
            SpellConstants.SpellImmunity,
            SpellConstants.SummonMonsterIV,
            SpellConstants.Tongues)]

        [TestCase(CharacterClassConstants.Cleric + ":5",
            SpellConstants.Atonement,
            SpellConstants.BreakEnchantment,
            SpellConstants.Command_Greater,
            SpellConstants.Commune,
            SpellConstants.CureLightWounds_Mass,
            SpellConstants.InflictLightWounds_Mass,
            SpellConstants.DispelEvil,
            SpellConstants.DispelChaos,
            SpellConstants.DispelGood,
            SpellConstants.DispelLaw,
            SpellConstants.DisruptingWeapon,
            SpellConstants.FlameStrike,
            SpellConstants.Hallow,
            SpellConstants.InsectPlague,
            SpellConstants.MarkOfJustice,
            SpellConstants.PlaneShift,
            SpellConstants.RaiseDead,
            SpellConstants.RighteousMight,
            SpellConstants.Scrying,
            SpellConstants.SlayLiving,
            SpellConstants.SpellResistance,
            SpellConstants.SummonMonsterV,
            SpellConstants.SymbolOfPain,
            SpellConstants.SymbolOfSleep,
            SpellConstants.TrueSeeing,
            SpellConstants.Unhallow,
            SpellConstants.WallOfStone)]

        [TestCase(CharacterClassConstants.Cleric + ":6",
            SpellConstants.AnimateObjects,
            SpellConstants.AntilifeShell,
            SpellConstants.Banishment,
            SpellConstants.BearsEndurance_Mass,
            SpellConstants.BladeBarrier,
            SpellConstants.BullsStrength_Mass,
            SpellConstants.CreateUndead,
            SpellConstants.CureModerateWounds_Mass,
            SpellConstants.InflictModerateWounds_Mass,
            SpellConstants.DispelMagic_Greater,
            SpellConstants.EaglesSplendor_Mass,
            SpellConstants.FindThePath,
            SpellConstants.Forbiddance,
            SpellConstants.GeasQuest,
            SpellConstants.GlyphOfWarding_Greater,
            SpellConstants.Heal,
            SpellConstants.Harm,
            SpellConstants.HeroesFeast,
            SpellConstants.OwlsWisdom_Mass,
            SpellConstants.PlanarAlly,
            SpellConstants.SummonMonsterVI,
            SpellConstants.SymbolOfFear,
            SpellConstants.SymbolOfPersuasion,
            SpellConstants.UndeathToDeath,
            SpellConstants.WindWalk,
            SpellConstants.WordOfRecall)]

        [TestCase(CharacterClassConstants.Cleric + ":7",
            SpellConstants.Blasphemy,
            SpellConstants.ControlWeather,
            SpellConstants.CureSeriousWounds_Mass,
            SpellConstants.InflictSeriousWounds_Mass,
            SpellConstants.Destruction,
            SpellConstants.Dictum,
            SpellConstants.EtherealJaunt,
            SpellConstants.HolyWord,
            SpellConstants.Refuge,
            SpellConstants.Regenerate,
            SpellConstants.Repulsion,
            SpellConstants.Restoration_Greater,
            SpellConstants.Resurrection,
            SpellConstants.Scrying_Greater,
            SpellConstants.SummonMonsterVII,
            SpellConstants.SymbolOfStunning,
            SpellConstants.SymbolOfWeakness,
            SpellConstants.WordOfChaos)]

        [TestCase(CharacterClassConstants.Cleric + ":8",
            SpellConstants.AntimagicField,
            SpellConstants.CloakOfChaos,
            SpellConstants.CreateGreaterUndead,
            SpellConstants.CureCriticalWounds_Mass,
            SpellConstants.InflictCriticalWounds_Mass,
            SpellConstants.DimensionalLock,
            SpellConstants.DiscernLocation,
            SpellConstants.Earthquake,
            SpellConstants.FireStorm,
            SpellConstants.HolyAura,
            SpellConstants.PlanarAlly_Greater,
            SpellConstants.ShieldOfLaw,
            SpellConstants.SpellImmunity_Greater,
            SpellConstants.SummonMonsterVIII,
            SpellConstants.SymbolOfDeath,
            SpellConstants.SymbolOfInsanity,
            SpellConstants.UnholyAura)]

        [TestCase(CharacterClassConstants.Cleric + ":9",
            SpellConstants.AstralProjection,
            SpellConstants.EnergyDrain,
            SpellConstants.Etherealness,
            SpellConstants.Gate,
            SpellConstants.Heal_Mass,
            SpellConstants.Harm_Mass,
            SpellConstants.Implosion,
            SpellConstants.Miracle,
            SpellConstants.SoulBind,
            SpellConstants.StormOfVengeance,
            SpellConstants.SummonMonsterIX,
            SpellConstants.TrueResurrection)]

        [TestCase(CharacterClassConstants.Domains.Death + ":0")]

        [TestCase(CharacterClassConstants.Domains.Death + ":1", SpellConstants.CauseFear)]

        [TestCase(CharacterClassConstants.Domains.Death + ":2", SpellConstants.DeathKnell)]

        [TestCase(CharacterClassConstants.Domains.Death + ":3", SpellConstants.AnimateDead)]

        [TestCase(CharacterClassConstants.Domains.Death + ":4", SpellConstants.DeathWard)]

        [TestCase(CharacterClassConstants.Domains.Death + ":5", SpellConstants.SlayLiving)]

        [TestCase(CharacterClassConstants.Domains.Death + ":6", SpellConstants.CreateUndead)]

        [TestCase(CharacterClassConstants.Domains.Death + ":7", SpellConstants.Destruction)]

        [TestCase(CharacterClassConstants.Domains.Death + ":8", SpellConstants.CreateGreaterUndead)]

        [TestCase(CharacterClassConstants.Domains.Death + ":9", SpellConstants.WailOfTheBanshee)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":0")]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":1", SpellConstants.InflictLightWounds)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":2", SpellConstants.Shatter)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":3", SpellConstants.Contagion)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":4", SpellConstants.InflictCriticalWounds)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":5", SpellConstants.InflictLightWounds_Mass)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":6", SpellConstants.Harm)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":7", SpellConstants.Disintegrate)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":8", SpellConstants.Earthquake)]

        [TestCase(CharacterClassConstants.Domains.Destruction + ":9", SpellConstants.Implosion)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":0")]

        [TestCase(CharacterClassConstants.Domains.Earth + ":1", SpellConstants.MagicStone)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":2", SpellConstants.SoftenEarthAndStone)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":3", SpellConstants.StoneShape)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":4", SpellConstants.SpikeStones)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":5", SpellConstants.WallOfStone)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":6", SpellConstants.Stoneskin)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":7", SpellConstants.Earthquake)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":8", SpellConstants.IronBody)]

        [TestCase(CharacterClassConstants.Domains.Earth + ":9", SpellConstants.ElementalSwarm)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":0")]

        [TestCase(CharacterClassConstants.Domains.Evil + ":1", SpellConstants.ProtectionFromGood)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":2", SpellConstants.Desecrate)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":3", SpellConstants.MagicCircleAgainstGood)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":4", SpellConstants.UnholyBlight)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":5", SpellConstants.DispelGood)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":6", SpellConstants.CreateUndead)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":7", SpellConstants.Blasphemy)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":8", SpellConstants.UnholyAura)]

        [TestCase(CharacterClassConstants.Domains.Evil + ":9", SpellConstants.SummonMonsterIX)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":0")]

        [TestCase(CharacterClassConstants.Domains.Fire + ":1", SpellConstants.BurningHands)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":2", SpellConstants.ProduceFlame)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":3", SpellConstants.ResistEnergy)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":4", SpellConstants.WallOfFire)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":5", SpellConstants.FireShield)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":6", SpellConstants.FireSeeds)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":7", SpellConstants.FireStorm)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":8", SpellConstants.IncendiaryCloud)]

        [TestCase(CharacterClassConstants.Domains.Fire + ":9", SpellConstants.ElementalSwarm)]

        [TestCase(CharacterClassConstants.Domains.Good + ":0")]

        [TestCase(CharacterClassConstants.Domains.Good + ":1", SpellConstants.ProtectionFromEvil)]

        [TestCase(CharacterClassConstants.Domains.Good + ":2", SpellConstants.Aid)]

        [TestCase(CharacterClassConstants.Domains.Good + ":3", SpellConstants.MagicCircleAgainstEvil)]

        [TestCase(CharacterClassConstants.Domains.Good + ":4", SpellConstants.HolySmite)]

        [TestCase(CharacterClassConstants.Domains.Good + ":5", SpellConstants.DispelEvil)]

        [TestCase(CharacterClassConstants.Domains.Good + ":6", SpellConstants.BladeBarrier)]

        [TestCase(CharacterClassConstants.Domains.Good + ":7", SpellConstants.HolyWord)]

        [TestCase(CharacterClassConstants.Domains.Good + ":8", SpellConstants.HolyAura)]

        [TestCase(CharacterClassConstants.Domains.Good + ":9", SpellConstants.SummonMonsterIX)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":0")]

        [TestCase(CharacterClassConstants.Domains.Healing + ":1", SpellConstants.CureLightWounds)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":2", SpellConstants.CureModerateWounds)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":3", SpellConstants.CureSeriousWounds)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":4", SpellConstants.CureCriticalWounds)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":5", SpellConstants.CureLightWounds_Mass)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":6", SpellConstants.Heal)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":7", SpellConstants.Regenerate)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":8", SpellConstants.CureCriticalWounds_Mass)]

        [TestCase(CharacterClassConstants.Domains.Healing + ":9", SpellConstants.Heal_Mass)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":0")]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":1", SpellConstants.DetectSecretDoors)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":2", SpellConstants.DetectThoughts)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":3", SpellConstants.ClairaudienceClairvoyance)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":4", SpellConstants.Divination)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":5", SpellConstants.TrueSeeing)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":6", SpellConstants.FindThePath)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":7", SpellConstants.LegendLore)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":8", SpellConstants.DiscernLocation)]

        [TestCase(CharacterClassConstants.Domains.Knowledge + ":9", SpellConstants.Foresight)]

        [TestCase(CharacterClassConstants.Domains.Law + ":0")]

        [TestCase(CharacterClassConstants.Domains.Law + ":1", SpellConstants.ProtectionFromChaos)]

        [TestCase(CharacterClassConstants.Domains.Law + ":2", SpellConstants.CalmEmotions)]

        [TestCase(CharacterClassConstants.Domains.Law + ":3", SpellConstants.MagicCircleAgainstChaos)]

        [TestCase(CharacterClassConstants.Domains.Law + ":4", SpellConstants.OrdersWrath)]

        [TestCase(CharacterClassConstants.Domains.Law + ":5", SpellConstants.DispelChaos)]

        [TestCase(CharacterClassConstants.Domains.Law + ":6", SpellConstants.HoldMonster)]

        [TestCase(CharacterClassConstants.Domains.Law + ":7", SpellConstants.Dictum)]

        [TestCase(CharacterClassConstants.Domains.Law + ":8", SpellConstants.ShieldOfLaw)]

        [TestCase(CharacterClassConstants.Domains.Law + ":9", SpellConstants.SummonMonsterIX)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":0")]

        [TestCase(CharacterClassConstants.Domains.Luck + ":1", SpellConstants.EntropicShield)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":2", SpellConstants.Aid)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":3", SpellConstants.ProtectionFromEnergy)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":4", SpellConstants.FreedomOfMovement)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":5", SpellConstants.BreakEnchantment)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":6", SpellConstants.Mislead)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":7", SpellConstants.SpellTurning)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":8", SpellConstants.MomentOfPrescience)]

        [TestCase(CharacterClassConstants.Domains.Luck + ":9", SpellConstants.Miracle)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":0")]

        [TestCase(CharacterClassConstants.Domains.Magic + ":1", SpellConstants.NystulsMagicAura)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":2", SpellConstants.Identify)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":3", SpellConstants.DispelMagic)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":4", SpellConstants.ImbueWithSpellAbility)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":5", SpellConstants.SpellResistance)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":6", SpellConstants.AntimagicField)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":7", SpellConstants.SpellTurning)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":8", SpellConstants.ProtectionFromSpells)]

        [TestCase(CharacterClassConstants.Domains.Magic + ":9", SpellConstants.MordenkainensDisjunction)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":0")]

        [TestCase(CharacterClassConstants.Domains.Plant + ":1", SpellConstants.Entangle)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":2", SpellConstants.Barkskin)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":3", SpellConstants.PlantGrowth)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":4", SpellConstants.CommandPlants)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":5", SpellConstants.WallOfThorns)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":6", SpellConstants.RepelWood)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":7", SpellConstants.AnimatePlants)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":8", SpellConstants.ControlPlants)]

        [TestCase(CharacterClassConstants.Domains.Plant + ":9", SpellConstants.Shambler)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":0")]

        [TestCase(CharacterClassConstants.Domains.Protection + ":1", SpellConstants.Sanctuary)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":2", SpellConstants.ShieldOther)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":3", SpellConstants.ProtectionFromEnergy)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":4", SpellConstants.SpellImmunity)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":5", SpellConstants.SpellResistance)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":6", SpellConstants.AntimagicField)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":7", SpellConstants.Repulsion)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":8", SpellConstants.MindBlank)]

        [TestCase(CharacterClassConstants.Domains.Protection + ":9", SpellConstants.PrismaticSphere)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":0")]

        [TestCase(CharacterClassConstants.Domains.Strength + ":1", SpellConstants.EnlargePerson)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":2", SpellConstants.BullsStrength)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":3", SpellConstants.MagicVestment)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":4", SpellConstants.SpellImmunity)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":5", SpellConstants.RighteousMight)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":6", SpellConstants.Stoneskin)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":7", SpellConstants.BigbysGraspingHand)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":8", SpellConstants.BigbysClenchedFist)]

        [TestCase(CharacterClassConstants.Domains.Strength + ":9", SpellConstants.BigbysCrushingHand)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":0")]

        [TestCase(CharacterClassConstants.Domains.Sun + ":1", SpellConstants.EndureElements)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":2", SpellConstants.HeatMetal)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":3", SpellConstants.SearingLight)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":4", SpellConstants.FireShield)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":5", SpellConstants.FlameStrike)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":6", SpellConstants.FireSeeds)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":7", SpellConstants.Sunbeam)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":8", SpellConstants.Sunburst)]

        [TestCase(CharacterClassConstants.Domains.Sun + ":9", SpellConstants.PrismaticSphere)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":0")]

        [TestCase(CharacterClassConstants.Domains.Travel + ":1", SpellConstants.Longstrider)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":2", SpellConstants.LocateObject)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":3", SpellConstants.Fly)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":4", SpellConstants.DimensionDoor)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":5", SpellConstants.Teleport)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":6", SpellConstants.FindThePath)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":7", SpellConstants.Teleport_Greater)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":8", SpellConstants.PhaseDoor)]

        [TestCase(CharacterClassConstants.Domains.Travel + ":9", SpellConstants.AstralProjection)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":0")]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":1", SpellConstants.DisguiseSelf)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":2", SpellConstants.Invisibility)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":3", SpellConstants.Nondetection)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":4", SpellConstants.Confusion)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":5", SpellConstants.FalseVision)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":6", SpellConstants.Mislead)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":7", SpellConstants.Screen)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":8", SpellConstants.PolymorphAnyObject)]

        [TestCase(CharacterClassConstants.Domains.Trickery + ":9", SpellConstants.TimeStop)]

        [TestCase(CharacterClassConstants.Domains.War + ":0")]

        [TestCase(CharacterClassConstants.Domains.War + ":1", SpellConstants.MagicWeapon)]

        [TestCase(CharacterClassConstants.Domains.War + ":2", SpellConstants.SpiritualWeapon)]

        [TestCase(CharacterClassConstants.Domains.War + ":3", SpellConstants.MagicVestment)]

        [TestCase(CharacterClassConstants.Domains.War + ":4", SpellConstants.DivinePower)]

        [TestCase(CharacterClassConstants.Domains.War + ":5", SpellConstants.FlameStrike)]

        [TestCase(CharacterClassConstants.Domains.War + ":6", SpellConstants.BladeBarrier)]

        [TestCase(CharacterClassConstants.Domains.War + ":7", SpellConstants.PowerWordBlind)]

        [TestCase(CharacterClassConstants.Domains.War + ":8", SpellConstants.PowerWordStun)]

        [TestCase(CharacterClassConstants.Domains.War + ":9", SpellConstants.PowerWordKill)]

        [TestCase(CharacterClassConstants.Domains.Water + ":0")]

        [TestCase(CharacterClassConstants.Domains.Water + ":1", SpellConstants.ObscuringMist)]

        [TestCase(CharacterClassConstants.Domains.Water + ":2", SpellConstants.FogCloud)]

        [TestCase(CharacterClassConstants.Domains.Water + ":3", SpellConstants.WaterBreathing)]

        [TestCase(CharacterClassConstants.Domains.Water + ":4", SpellConstants.ControlWater)]

        [TestCase(CharacterClassConstants.Domains.Water + ":5", SpellConstants.IceStorm)]

        [TestCase(CharacterClassConstants.Domains.Water + ":6", SpellConstants.ConeOfCold)]

        [TestCase(CharacterClassConstants.Domains.Water + ":7", SpellConstants.AcidFog)]

        [TestCase(CharacterClassConstants.Domains.Water + ":8", SpellConstants.HorridWilting)]

        [TestCase(CharacterClassConstants.Domains.Water + ":9", SpellConstants.ElementalSwarm)]

        [TestCase(CharacterClassConstants.Druid + ":0",
            SpellConstants.CreateWater,
            SpellConstants.CureMinorWounds,
            SpellConstants.DetectMagic,
            SpellConstants.DetectPoison,
            SpellConstants.Flare,
            SpellConstants.Guidance,
            SpellConstants.KnowDirection,
            SpellConstants.Light,
            SpellConstants.Mending,
            SpellConstants.PurifyFoodAndDrink,
            SpellConstants.ReadMagic,
            SpellConstants.Resistance,
            SpellConstants.Virtue)]

        [TestCase(CharacterClassConstants.Druid + ":1",
            SpellConstants.CalmAnimals,
            SpellConstants.CharmAnimal,
            SpellConstants.CureLightWounds,
            SpellConstants.DetectAnimalsOrPlants,
            SpellConstants.DetectSnaresAndPits,
            SpellConstants.EndureElements,
            SpellConstants.Entangle,
            SpellConstants.FaerieFire,
            SpellConstants.Goodberry,
            SpellConstants.HideFromAnimals,
            SpellConstants.Jump,
            SpellConstants.Longstrider,
            SpellConstants.MagicFang,
            SpellConstants.MagicStone,
            SpellConstants.ObscuringMist,
            SpellConstants.PassWithoutTrace,
            SpellConstants.ProduceFlame,
            SpellConstants.Shillelagh,
            SpellConstants.SpeakWithAnimals,
            SpellConstants.SummonNaturesAllyI)]

        [TestCase(CharacterClassConstants.Druid + ":2",
            SpellConstants.AnimalMessenger,
            SpellConstants.AnimalTrance,
            SpellConstants.Barkskin,
            SpellConstants.BearsEndurance,
            SpellConstants.BullsStrength,
            SpellConstants.CatsGrace,
            SpellConstants.ChillMetal,
            SpellConstants.DelayPoison,
            SpellConstants.FireTrap,
            SpellConstants.FlameBlade,
            SpellConstants.FlamingSphere,
            SpellConstants.FogCloud,
            SpellConstants.GustOfWind,
            SpellConstants.HeatMetal,
            SpellConstants.HoldAnimal,
            SpellConstants.OwlsWisdom,
            SpellConstants.ReduceAnimal,
            SpellConstants.ResistEnergy,
            SpellConstants.Restoration_Lesser,
            SpellConstants.SoftenEarthAndStone,
            SpellConstants.SpiderClimb,
            SpellConstants.SummonNaturesAllyII,
            SpellConstants.SummonSwarm,
            SpellConstants.TreeShape,
            SpellConstants.WarpWood,
            SpellConstants.WoodShape)]

        [TestCase(CharacterClassConstants.Druid + ":3",
            SpellConstants.CallLightning,
            SpellConstants.Contagion,
            SpellConstants.CureModerateWounds,
            SpellConstants.Daylight,
            SpellConstants.DiminishPlants,
            SpellConstants.DominateAnimal,
            SpellConstants.MagicFang_Greater,
            SpellConstants.MeldIntoStone,
            SpellConstants.NeutralizePoison,
            SpellConstants.PlantGrowth,
            SpellConstants.Poison,
            SpellConstants.ProtectionFromEnergy,
            SpellConstants.Quench,
            SpellConstants.RemoveDisease,
            SpellConstants.SleetStorm,
            SpellConstants.Snare,
            SpellConstants.SpeakWithPlants,
            SpellConstants.SpikeGrowth,
            SpellConstants.StoneShape,
            SpellConstants.SummonNaturesAllyIII,
            SpellConstants.WaterBreathing,
            SpellConstants.WindWall)]

        [TestCase(CharacterClassConstants.Druid + ":4",
            SpellConstants.AirWalk,
            SpellConstants.AntiplantShell,
            SpellConstants.Blight,
            SpellConstants.CommandPlants,
            SpellConstants.ControlWater,
            SpellConstants.CureSeriousWounds,
            SpellConstants.DispelMagic,
            SpellConstants.FlameStrike,
            SpellConstants.FreedomOfMovement,
            SpellConstants.GiantVermin,
            SpellConstants.IceStorm,
            SpellConstants.Reincarnate,
            SpellConstants.RepelVermin,
            SpellConstants.RustingGrasp,
            SpellConstants.Scrying,
            SpellConstants.SpikeStones,
            SpellConstants.SummonNaturesAllyIV)]

        [TestCase(CharacterClassConstants.Druid + ":5",
            SpellConstants.AnimalGrowth,
            SpellConstants.Atonement,
            SpellConstants.Awaken,
            SpellConstants.BalefulPolymorph,
            SpellConstants.CallLightningStorm,
            SpellConstants.CommuneWithNature,
            SpellConstants.ControlWinds,
            SpellConstants.CureCriticalWounds,
            SpellConstants.DeathWard,
            SpellConstants.Hallow,
            SpellConstants.InsectPlague,
            SpellConstants.Stoneskin,
            SpellConstants.SummonNaturesAllyV,
            SpellConstants.TransmuteMudToRock,
            SpellConstants.TransmuteRockToMud,
            SpellConstants.TreeStride,
            SpellConstants.Unhallow,
            SpellConstants.WallOfFire,
            SpellConstants.WallOfThorns)]

        [TestCase(CharacterClassConstants.Druid + ":6",
            SpellConstants.AntilifeShell,
            SpellConstants.BearsEndurance_Mass,
            SpellConstants.BullsStrength_Mass,
            SpellConstants.CatsGrace_Mass,
            SpellConstants.CureLightWounds_Mass,
            SpellConstants.DispelMagic_Greater,
            SpellConstants.FindThePath,
            SpellConstants.FireSeeds,
            SpellConstants.Ironwood,
            SpellConstants.Liveoak,
            SpellConstants.MoveEarth,
            SpellConstants.OwlsWisdom_Mass,
            SpellConstants.RepelWood,
            SpellConstants.Spellstaff,
            SpellConstants.StoneTell,
            SpellConstants.SummonNaturesAllyVI,
            SpellConstants.TransportViaPlants,
            SpellConstants.WallOfStone)]

        [TestCase(CharacterClassConstants.Druid + ":7",
            SpellConstants.AnimatePlants,
            SpellConstants.Changestaff,
            SpellConstants.ControlWeather,
            SpellConstants.CreepingDoom,
            SpellConstants.CureModerateWounds_Mass,
            SpellConstants.FireStorm,
            SpellConstants.Heal,
            SpellConstants.Scrying_Greater,
            SpellConstants.SummonNaturesAllyVII,
            SpellConstants.Sunbeam,
            SpellConstants.TransmuteMetalToWood,
            SpellConstants.TrueSeeing,
            SpellConstants.WindWalk)]

        [TestCase(CharacterClassConstants.Druid + ":8",
            SpellConstants.AnimalShapes,
            SpellConstants.ControlPlants,
            SpellConstants.CureSeriousWounds_Mass,
            SpellConstants.Earthquake,
            SpellConstants.FingerOfDeath,
            SpellConstants.RepelMetalOrStone,
            SpellConstants.ReverseGravity,
            SpellConstants.SummonNaturesAllyVIII,
            SpellConstants.Sunburst,
            SpellConstants.Whirlwind,
            SpellConstants.WordOfRecall)]

        [TestCase(CharacterClassConstants.Druid + ":9",
            SpellConstants.Antipathy,
            SpellConstants.CureCriticalWounds_Mass,
            SpellConstants.ElementalSwarm,
            SpellConstants.Foresight,
            SpellConstants.Regenerate,
            SpellConstants.Shambler,
            SpellConstants.Shapechange,
            SpellConstants.StormOfVengeance,
            SpellConstants.SummonNaturesAllyIX,
            SpellConstants.Sympathy)]

        [TestCase(CharacterClassConstants.Paladin + ":1",
            SpellConstants.Bless,
            SpellConstants.BlessWater,
            SpellConstants.BlessWeapon,
            SpellConstants.CreateWater,
            SpellConstants.CureLightWounds,
            SpellConstants.DetectPoison,
            SpellConstants.DetectUndead,
            SpellConstants.DivineFavor,
            SpellConstants.EndureElements,
            SpellConstants.MagicWeapon,
            SpellConstants.ProtectionFromChaos,
            SpellConstants.ProtectionFromEvil,
            SpellConstants.ReadMagic,
            SpellConstants.Resistance,
            SpellConstants.Restoration_Lesser,
            SpellConstants.Virtue)]

        [TestCase(CharacterClassConstants.Paladin + ":2",
            SpellConstants.BullsStrength,
            SpellConstants.DelayPoison,
            SpellConstants.EaglesSplendor,
            SpellConstants.OwlsWisdom,
            SpellConstants.RemoveParalysis,
            SpellConstants.ResistEnergy,
            SpellConstants.ShieldOther,
            SpellConstants.UndetectableAlignment,
            SpellConstants.ZoneOfTruth)]

        [TestCase(CharacterClassConstants.Paladin + ":3",
            SpellConstants.CureModerateWounds,
            SpellConstants.Daylight,
            SpellConstants.DiscernLies,
            SpellConstants.DispelMagic,
            SpellConstants.HealMount,
            SpellConstants.MagicCircleAgainstChaos,
            SpellConstants.MagicCircleAgainstEvil,
            SpellConstants.MagicWeapon_Greater,
            SpellConstants.Prayer,
            SpellConstants.RemoveBlindnessDeafness,
            SpellConstants.RemoveCurse)]

        [TestCase(CharacterClassConstants.Paladin + ":4",
            SpellConstants.BreakEnchantment,
            SpellConstants.CureSeriousWounds,
            SpellConstants.DeathWard,
            SpellConstants.DispelChaos,
            SpellConstants.DispelEvil,
            SpellConstants.HolySword,
            SpellConstants.MarkOfJustice,
            SpellConstants.NeutralizePoison,
            SpellConstants.Restoration)]

        [TestCase(CharacterClassConstants.Ranger + ":1",
            SpellConstants.Alarm,
            SpellConstants.AnimalMessenger,
            SpellConstants.CalmAnimals,
            SpellConstants.CharmAnimal,
            SpellConstants.DelayPoison,
            SpellConstants.DetectAnimalsOrPlants,
            SpellConstants.DetectPoison,
            SpellConstants.DetectSnaresAndPits,
            SpellConstants.EndureElements,
            SpellConstants.Entangle,
            SpellConstants.HideFromAnimals,
            SpellConstants.Jump,
            SpellConstants.Longstrider,
            SpellConstants.MagicFang,
            SpellConstants.PassWithoutTrace,
            SpellConstants.ReadMagic,
            SpellConstants.ResistEnergy,
            SpellConstants.SpeakWithAnimals,
            SpellConstants.SummonNaturesAllyI)]

        [TestCase(CharacterClassConstants.Ranger + ":2",
            SpellConstants.Barkskin,
            SpellConstants.BearsEndurance,
            SpellConstants.CatsGrace,
            SpellConstants.CureLightWounds,
            SpellConstants.HoldAnimal,
            SpellConstants.OwlsWisdom,
            SpellConstants.ProtectionFromEnergy,
            SpellConstants.Snare,
            SpellConstants.SpeakWithPlants,
            SpellConstants.SpikeGrowth,
            SpellConstants.SummonNaturesAllyII,
            SpellConstants.WindWall)]

        [TestCase(CharacterClassConstants.Ranger + ":3",
            SpellConstants.CommandPlants,
            SpellConstants.CureModerateWounds,
            SpellConstants.Darkvision,
            SpellConstants.DiminishPlants,
            SpellConstants.MagicFang_Greater,
            SpellConstants.NeutralizePoison,
            SpellConstants.PlantGrowth,
            SpellConstants.ReduceAnimal,
            SpellConstants.RemoveDisease,
            SpellConstants.RepelVermin,
            SpellConstants.SummonNaturesAllyIII,
            SpellConstants.TreeShape,
            SpellConstants.WaterWalk)]

        [TestCase(CharacterClassConstants.Ranger + ":4",
            SpellConstants.AnimalGrowth,
            SpellConstants.CommuneWithNature,
            SpellConstants.CureSeriousWounds,
            SpellConstants.FreedomOfMovement,
            SpellConstants.Nondetection,
            SpellConstants.SummonNaturesAllyIV,
            SpellConstants.TreeStride)]

        [TestCase(CharacterClassConstants.Sorcerer + ":0",
            SpellConstants.AcidSplash,
            SpellConstants.Resistance,
            SpellConstants.DetectPoison,
            SpellConstants.DetectMagic,
            SpellConstants.ReadMagic,
            SpellConstants.Daze,
            SpellConstants.DancingLights,
            SpellConstants.Flare,
            SpellConstants.Light,
            SpellConstants.RayOfFrost,
            SpellConstants.GhostSound,
            SpellConstants.DisruptUndead,
            SpellConstants.TouchOfFatigue,
            SpellConstants.MageHand,
            SpellConstants.Mending,
            SpellConstants.Message,
            SpellConstants.OpenClose,
            SpellConstants.ArcaneMark,
            SpellConstants.Prestidigitation)]

        [TestCase(CharacterClassConstants.Sorcerer + ":1",
            SpellConstants.Alarm,
            SpellConstants.EndureElements,
            SpellConstants.HoldPortal,
            SpellConstants.ProtectionFromChaos,
            SpellConstants.ProtectionFromEvil,
            SpellConstants.ProtectionFromGood,
            SpellConstants.ProtectionFromLaw,
            SpellConstants.Shield,
            SpellConstants.Grease,
            SpellConstants.MageArmor,
            SpellConstants.Mount,
            SpellConstants.ObscuringMist,
            SpellConstants.SummonMonsterI,
            SpellConstants.UnseenServant,
            SpellConstants.ComprehendLanguages,
            SpellConstants.DetectSecretDoors,
            SpellConstants.DetectUndead,
            SpellConstants.Identify,
            SpellConstants.TrueStrike,
            SpellConstants.CharmPerson,
            SpellConstants.Hypnotism,
            SpellConstants.Sleep,
            SpellConstants.BurningHands,
            SpellConstants.TensersFloatingDisk,
            SpellConstants.MagicMissile,
            SpellConstants.ShockingGrasp,
            SpellConstants.ColorSpray,
            SpellConstants.DisguiseSelf,
            SpellConstants.NystulsMagicAura,
            SpellConstants.SilentImage,
            SpellConstants.Ventriloquism,
            SpellConstants.CauseFear,
            SpellConstants.ChillTouch,
            SpellConstants.RayOfEnfeeblement,
            SpellConstants.AnimateRope,
            SpellConstants.EnlargePerson,
            SpellConstants.Erase,
            SpellConstants.ExpeditiousRetreat,
            SpellConstants.FeatherFall,
            SpellConstants.Jump,
            SpellConstants.MagicWeapon,
            SpellConstants.ReducePerson)]

        [TestCase(CharacterClassConstants.Sorcerer + ":2",
            SpellConstants.ArcaneLock,
            SpellConstants.ObscureObject,
            SpellConstants.ProtectionFromArrows,
            SpellConstants.ResistEnergy,
            SpellConstants.MelfsAcidArrow,
            SpellConstants.FogCloud,
            SpellConstants.Glitterdust,
            SpellConstants.SummonMonsterII,
            SpellConstants.SummonSwarm,
            SpellConstants.Web,
            SpellConstants.DetectThoughts,
            SpellConstants.LocateObject,
            SpellConstants.SeeInvisibility,
            SpellConstants.DazeMonster,
            SpellConstants.TashasHideousLaughter,
            SpellConstants.TouchOfIdiocy,
            SpellConstants.ContinualFlame,
            SpellConstants.Darkness,
            SpellConstants.FlamingSphere,
            SpellConstants.GustOfWind,
            SpellConstants.ScorchingRay,
            SpellConstants.Shatter,
            SpellConstants.Blur,
            SpellConstants.HypnoticPattern,
            SpellConstants.Invisibility,
            SpellConstants.MagicMouth,
            SpellConstants.MinorImage,
            SpellConstants.MirrorImage,
            SpellConstants.Misdirection,
            SpellConstants.LeomundsTrap,
            SpellConstants.BlindnessDeafness,
            SpellConstants.CommandUndead,
            SpellConstants.FalseLife,
            SpellConstants.GhoulTouch,
            SpellConstants.Scare,
            SpellConstants.SpectralHand,
            SpellConstants.AlterSelf,
            SpellConstants.BearsEndurance,
            SpellConstants.BullsStrength,
            SpellConstants.CatsGrace,
            SpellConstants.Darkvision,
            SpellConstants.EaglesSplendor,
            SpellConstants.FoxsCunning,
            SpellConstants.Knock,
            SpellConstants.Levitate,
            SpellConstants.OwlsWisdom,
            SpellConstants.Pyrotechnics,
            SpellConstants.RopeTrick,
            SpellConstants.SpiderClimb,
            SpellConstants.WhisperingWind)]

        [TestCase(CharacterClassConstants.Sorcerer + ":3",
            SpellConstants.DispelMagic,
            SpellConstants.ExplosiveRunes,
            SpellConstants.MagicCircleAgainstChaos,
            SpellConstants.MagicCircleAgainstEvil,
            SpellConstants.MagicCircleAgainstGood,
            SpellConstants.MagicCircleAgainstLaw,
            SpellConstants.Nondetection,
            SpellConstants.ProtectionFromEnergy,
            SpellConstants.PhantomSteed,
            SpellConstants.SepiaSnakeSigil,
            SpellConstants.SleetStorm,
            SpellConstants.StinkingCloud,
            SpellConstants.SummonMonsterIII,
            SpellConstants.ArcaneSight,
            SpellConstants.ClairaudienceClairvoyance,
            SpellConstants.Tongues,
            SpellConstants.DeepSlumber,
            SpellConstants.Heroism,
            SpellConstants.HoldPerson,
            SpellConstants.Rage,
            SpellConstants.Suggestion,
            SpellConstants.Daylight,
            SpellConstants.Fireball,
            SpellConstants.LightningBolt,
            SpellConstants.LeomundsTinyHut,
            SpellConstants.WindWall,
            SpellConstants.Displacement,
            SpellConstants.IllusoryScript,
            SpellConstants.InvisibilitySphere,
            SpellConstants.MajorImage,
            SpellConstants.GentleRepose,
            SpellConstants.HaltUndead,
            SpellConstants.RayOfExhaustion,
            SpellConstants.VampiricTouch,
            SpellConstants.Blink,
            SpellConstants.FlameArrow,
            SpellConstants.Fly,
            SpellConstants.GaseousForm,
            SpellConstants.Haste,
            SpellConstants.KeenEdge,
            SpellConstants.MagicWeapon_Greater,
            SpellConstants.SecretPage,
            SpellConstants.ShrinkItem,
            SpellConstants.Slow,
            SpellConstants.WaterBreathing)]

        [TestCase(CharacterClassConstants.Sorcerer + ":4",
            SpellConstants.DimensionalAnchor,
            SpellConstants.FireTrap,
            SpellConstants.GlobeOfInvulnerability_Lesser,
            SpellConstants.RemoveCurse,
            SpellConstants.Stoneskin,
            SpellConstants.EvardsBlackTentacles,
            SpellConstants.DimensionDoor,
            SpellConstants.MinorCreation,
            SpellConstants.LeomundsSecureShelter,
            SpellConstants.SolidFog,
            SpellConstants.SummonMonsterIV,
            SpellConstants.ArcaneEye,
            SpellConstants.DetectScrying,
            SpellConstants.LocateCreature,
            SpellConstants.Scrying,
            SpellConstants.CharmMonster,
            SpellConstants.Confusion,
            SpellConstants.CrushingDespair,
            SpellConstants.Geas_Lesser,
            SpellConstants.FireShield,
            SpellConstants.IceStorm,
            SpellConstants.OtilukesResilientSphere,
            SpellConstants.Shout,
            SpellConstants.WallOfFire,
            SpellConstants.WallOfIce,
            SpellConstants.HallucinatoryTerrain,
            SpellConstants.IllusoryWall,
            SpellConstants.Invisibility_Greater,
            SpellConstants.PhantasmalKiller,
            SpellConstants.RainbowPattern,
            SpellConstants.ShadowConjuration,
            SpellConstants.AnimateDead,
            SpellConstants.BestowCurse,
            SpellConstants.Contagion,
            SpellConstants.Enervation,
            SpellConstants.Fear,
            SpellConstants.EnlargePerson_Mass,
            SpellConstants.Polymorph,
            SpellConstants.ReducePerson_Mass,
            SpellConstants.StoneShape)]

        [TestCase(CharacterClassConstants.Sorcerer + ":5",
            SpellConstants.BreakEnchantment,
            SpellConstants.Dismissal,
            SpellConstants.MordenkainensPrivateSanctum,
            SpellConstants.Cloudkill,
            SpellConstants.MordenkainensFaithfulHound,
            SpellConstants.MajorCreation,
            SpellConstants.PlanarBinding_Lesser,
            SpellConstants.LeomundsSecretChest,
            SpellConstants.SummonMonsterV,
            SpellConstants.Teleport,
            SpellConstants.WallOfStone,
            SpellConstants.ContactOtherPlane,
            SpellConstants.PryingEyes,
            SpellConstants.RarysTelepathicBond,
            SpellConstants.DominatePerson,
            SpellConstants.Feeblemind,
            SpellConstants.HoldMonster,
            SpellConstants.MindFog,
            SpellConstants.SymbolOfSleep,
            SpellConstants.ConeOfCold,
            SpellConstants.BigbysInterposingHand,
            SpellConstants.Sending,
            SpellConstants.WallOfForce,
            SpellConstants.Dream,
            SpellConstants.FalseVision,
            SpellConstants.MirageArcana,
            SpellConstants.Nightmare,
            SpellConstants.PersistentImage,
            SpellConstants.Seeming,
            SpellConstants.ShadowEvocation,
            SpellConstants.Blight,
            SpellConstants.MagicJar,
            SpellConstants.SymbolOfPain,
            SpellConstants.WavesOfFatigue,
            SpellConstants.AnimalGrowth,
            SpellConstants.Fabricate,
            SpellConstants.OverlandFlight,
            SpellConstants.Passwall,
            SpellConstants.Telekinesis,
            SpellConstants.TransmuteMudToRock,
            SpellConstants.TransmuteRockToMud,
            SpellConstants.Permanency)]

        [TestCase(CharacterClassConstants.Sorcerer + ":6",
            SpellConstants.AntimagicField,
            SpellConstants.DispelMagic_Greater,
            SpellConstants.GlobeOfInvulnerability,
            SpellConstants.GuardsAndWards,
            SpellConstants.Repulsion,
            SpellConstants.AcidFog,
            SpellConstants.PlanarBinding,
            SpellConstants.SummonMonsterVI,
            SpellConstants.WallOfIron,
            SpellConstants.AnalyzeDweomer,
            SpellConstants.LegendLore,
            SpellConstants.TrueSeeing,
            SpellConstants.GeasQuest,
            SpellConstants.Heroism_Greater,
            SpellConstants.Suggestion_Mass,
            SpellConstants.SymbolOfPersuasion,
            SpellConstants.ChainLightning,
            SpellConstants.Contingency,
            SpellConstants.BigbysForcefulHand,
            SpellConstants.OtilukesFreezingSphere,
            SpellConstants.Mislead,
            SpellConstants.PermanentImage,
            SpellConstants.ProgrammedImage,
            SpellConstants.ShadowWalk,
            SpellConstants.Veil,
            SpellConstants.CircleOfDeath,
            SpellConstants.CreateUndead,
            SpellConstants.Eyebite,
            SpellConstants.SymbolOfFear,
            SpellConstants.UndeathToDeath,
            SpellConstants.BearsEndurance_Mass,
            SpellConstants.BullsStrength_Mass,
            SpellConstants.CatsGrace_Mass,
            SpellConstants.ControlWater,
            SpellConstants.Disintegrate,
            SpellConstants.EaglesSplendor_Mass,
            SpellConstants.FleshToStone,
            SpellConstants.FoxsCunning_Mass,
            SpellConstants.MoveEarth,
            SpellConstants.OwlsWisdom_Mass,
            SpellConstants.StoneToFlesh,
            SpellConstants.TensersTransformation)]

        [TestCase(CharacterClassConstants.Sorcerer + ":7",
            SpellConstants.Banishment,
            SpellConstants.Sequester,
            SpellConstants.SpellTurning,
            SpellConstants.DrawmijsInstantSummons,
            SpellConstants.MordenkainensMagnificentMansion,
            SpellConstants.PhaseDoor,
            SpellConstants.PlaneShift,
            SpellConstants.SummonMonsterVII,
            SpellConstants.Teleport_Greater,
            SpellConstants.TeleportObject,
            SpellConstants.ArcaneSight_Greater,
            SpellConstants.Scrying_Greater,
            SpellConstants.Vision,
            SpellConstants.HoldPerson_Mass,
            SpellConstants.Insanity,
            SpellConstants.PowerWordBlind,
            SpellConstants.SymbolOfStunning,
            SpellConstants.DelayedBlastFireball,
            SpellConstants.Forcecage,
            SpellConstants.BigbysGraspingHand,
            SpellConstants.MordenkainensSword,
            SpellConstants.PrismaticSpray,
            SpellConstants.Invisibility_Mass,
            SpellConstants.ProjectImage,
            SpellConstants.ShadowConjuration_Greater,
            SpellConstants.Simulacrum,
            SpellConstants.ControlUndead,
            SpellConstants.FingerOfDeath,
            SpellConstants.SymbolOfWeakness,
            SpellConstants.WavesOfExhaustion,
            SpellConstants.ControlWeather,
            SpellConstants.EtherealJaunt,
            SpellConstants.ReverseGravity,
            SpellConstants.Statue,
            SpellConstants.LimitedWish)]

        [TestCase(CharacterClassConstants.Sorcerer + ":8",
            SpellConstants.DimensionalLock,
            SpellConstants.MindBlank,
            SpellConstants.PrismaticWall,
            SpellConstants.ProtectionFromSpells,
            SpellConstants.IncendiaryCloud,
            SpellConstants.Maze,
            SpellConstants.PlanarBinding_Greater,
            SpellConstants.SummonMonsterVIII,
            SpellConstants.TrapTheSoul,
            SpellConstants.DiscernLocation,
            SpellConstants.MomentOfPrescience,
            SpellConstants.PryingEyes_Greater,
            SpellConstants.Antipathy,
            SpellConstants.Binding,
            SpellConstants.CharmMonster_Mass,
            SpellConstants.Demand,
            SpellConstants.OttosIrresistibleDance,
            SpellConstants.PowerWordStun,
            SpellConstants.SymbolOfInsanity,
            SpellConstants.Sympathy,
            SpellConstants.BigbysClenchedFist,
            SpellConstants.PolarRay,
            SpellConstants.Shout_Greater,
            SpellConstants.Sunburst,
            SpellConstants.OtilukesTelekineticSphere,
            SpellConstants.ScintillatingPattern,
            SpellConstants.Screen,
            SpellConstants.ShadowEvocation_Greater,
            SpellConstants.Clone,
            SpellConstants.CreateGreaterUndead,
            SpellConstants.HorridWilting,
            SpellConstants.SymbolOfDeath,
            SpellConstants.IronBody,
            SpellConstants.PolymorphAnyObject,
            SpellConstants.TemporalStasis)]

        [TestCase(CharacterClassConstants.Sorcerer + ":9",
            SpellConstants.Freedom,
            SpellConstants.Imprisonment,
            SpellConstants.MordenkainensDisjunction,
            SpellConstants.PrismaticSphere,
            SpellConstants.Gate,
            SpellConstants.Refuge,
            SpellConstants.SummonMonsterIX,
            SpellConstants.TeleportationCircle,
            SpellConstants.Foresight,
            SpellConstants.DominateMonster,
            SpellConstants.HoldMonster_Mass,
            SpellConstants.PowerWordKill,
            SpellConstants.BigbysCrushingHand,
            SpellConstants.MeteorSwarm,
            SpellConstants.Shades,
            SpellConstants.Weird,
            SpellConstants.AstralProjection,
            SpellConstants.EnergyDrain,
            SpellConstants.SoulBind,
            SpellConstants.WailOfTheBanshee,
            SpellConstants.Etherealness,
            SpellConstants.Shapechange,
            SpellConstants.TimeStop,
            SpellConstants.Wish)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":0", SpellConstants.Resistance)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":1",
            SpellConstants.Alarm,
            SpellConstants.EndureElements,
            SpellConstants.HoldPortal,
            SpellConstants.ProtectionFromChaos,
            SpellConstants.ProtectionFromEvil,
            SpellConstants.ProtectionFromGood,
            SpellConstants.ProtectionFromLaw,
            SpellConstants.Shield)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":2",
            SpellConstants.ArcaneLock,
            SpellConstants.ObscureObject,
            SpellConstants.ProtectionFromArrows,
            SpellConstants.ResistEnergy)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":3",
            SpellConstants.DispelMagic,
            SpellConstants.ExplosiveRunes,
            SpellConstants.MagicCircleAgainstChaos,
            SpellConstants.MagicCircleAgainstEvil,
            SpellConstants.MagicCircleAgainstGood,
            SpellConstants.MagicCircleAgainstLaw,
            SpellConstants.Nondetection,
            SpellConstants.ProtectionFromEnergy)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":4",
            SpellConstants.DimensionalAnchor,
            SpellConstants.FireTrap,
            SpellConstants.GlobeOfInvulnerability_Lesser,
            SpellConstants.RemoveCurse,
            SpellConstants.Stoneskin)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":5",
            SpellConstants.BreakEnchantment,
            SpellConstants.Dismissal,
            SpellConstants.MordenkainensPrivateSanctum)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":6",
            SpellConstants.AntimagicField,
            SpellConstants.DispelMagic_Greater,
            SpellConstants.GlobeOfInvulnerability,
            SpellConstants.GuardsAndWards,
            SpellConstants.Repulsion)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":7",
            SpellConstants.Banishment,
            SpellConstants.Sequester,
            SpellConstants.SpellTurning)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":8",
            SpellConstants.DimensionalLock,
            SpellConstants.MindBlank,
            SpellConstants.PrismaticWall,
            SpellConstants.ProtectionFromSpells)]

        [TestCase(CharacterClassConstants.Schools.Abjuration + ":9",
            SpellConstants.Freedom,
            SpellConstants.Imprisonment,
            SpellConstants.MordenkainensDisjunction,
            SpellConstants.PrismaticSphere)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":0", SpellConstants.AcidSplash)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":1",
            SpellConstants.Grease,
            SpellConstants.MageArmor,
            SpellConstants.Mount,
            SpellConstants.ObscuringMist,
            SpellConstants.SummonMonsterI,
            SpellConstants.UnseenServant)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":2",
            SpellConstants.MelfsAcidArrow,
            SpellConstants.FogCloud,
            SpellConstants.Glitterdust,
            SpellConstants.SummonMonsterII,
            SpellConstants.SummonSwarm,
            SpellConstants.Web)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":3",
            SpellConstants.PhantomSteed,
            SpellConstants.SepiaSnakeSigil,
            SpellConstants.SleetStorm,
            SpellConstants.StinkingCloud,
            SpellConstants.SummonMonsterIII)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":4",
            SpellConstants.EvardsBlackTentacles,
            SpellConstants.DimensionDoor,
            SpellConstants.MinorCreation,
            SpellConstants.LeomundsSecureShelter,
            SpellConstants.SolidFog,
            SpellConstants.SummonMonsterIV)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":5",
            SpellConstants.Cloudkill,
            SpellConstants.MordenkainensFaithfulHound,
            SpellConstants.MajorCreation,
            SpellConstants.PlanarBinding_Lesser,
            SpellConstants.LeomundsSecretChest,
            SpellConstants.SummonMonsterV,
            SpellConstants.Teleport,
            SpellConstants.WallOfStone)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":6",
            SpellConstants.AcidFog,
            SpellConstants.PlanarBinding,
            SpellConstants.SummonMonsterVI,
            SpellConstants.WallOfIron)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":7",
            SpellConstants.DrawmijsInstantSummons,
            SpellConstants.MordenkainensMagnificentMansion,
            SpellConstants.PhaseDoor,
            SpellConstants.PlaneShift,
            SpellConstants.SummonMonsterVII,
            SpellConstants.Teleport_Greater,
            SpellConstants.TeleportObject)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":8",
            SpellConstants.IncendiaryCloud,
            SpellConstants.Maze,
            SpellConstants.PlanarBinding_Greater,
            SpellConstants.SummonMonsterVIII,
            SpellConstants.TrapTheSoul)]

        [TestCase(CharacterClassConstants.Schools.Conjuration + ":9",
            SpellConstants.Gate,
            SpellConstants.Refuge,
            SpellConstants.SummonMonsterIX,
            SpellConstants.TeleportationCircle)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":0",
            SpellConstants.DetectPoison,
            SpellConstants.DetectMagic,
            SpellConstants.ReadMagic)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":1",
            SpellConstants.ComprehendLanguages,
            SpellConstants.DetectSecretDoors,
            SpellConstants.DetectUndead,
            SpellConstants.Identify,
            SpellConstants.TrueStrike)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":2",
            SpellConstants.DetectThoughts,
            SpellConstants.LocateObject,
            SpellConstants.SeeInvisibility)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":3",
            SpellConstants.ArcaneSight,
            SpellConstants.ClairaudienceClairvoyance,
            SpellConstants.Tongues)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":4",
            SpellConstants.ArcaneEye,
            SpellConstants.DetectScrying,
            SpellConstants.LocateCreature,
            SpellConstants.Scrying)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":5",
            SpellConstants.ContactOtherPlane,
            SpellConstants.PryingEyes,
            SpellConstants.RarysTelepathicBond)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":6",
            SpellConstants.AnalyzeDweomer,
            SpellConstants.LegendLore,
            SpellConstants.TrueSeeing)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":7",
            SpellConstants.ArcaneSight_Greater,
            SpellConstants.Scrying_Greater,
            SpellConstants.Vision)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":8",
            SpellConstants.DiscernLocation,
            SpellConstants.MomentOfPrescience,
            SpellConstants.PryingEyes_Greater)]

        [TestCase(CharacterClassConstants.Schools.Divination + ":9", SpellConstants.Foresight)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":0", SpellConstants.Daze)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":1",
            SpellConstants.CharmPerson,
            SpellConstants.Hypnotism,
            SpellConstants.Sleep)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":2",
            SpellConstants.DazeMonster,
            SpellConstants.TashasHideousLaughter,
            SpellConstants.TouchOfIdiocy)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":3",
            SpellConstants.DeepSlumber,
            SpellConstants.Heroism,
            SpellConstants.HoldPerson,
            SpellConstants.Rage,
            SpellConstants.Suggestion)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":4",
            SpellConstants.CharmMonster,
            SpellConstants.Confusion,
            SpellConstants.CrushingDespair,
            SpellConstants.Geas_Lesser)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":5",
            SpellConstants.DominatePerson,
            SpellConstants.Feeblemind,
            SpellConstants.HoldMonster,
            SpellConstants.MindFog,
            SpellConstants.SymbolOfSleep)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":6",
            SpellConstants.GeasQuest,
            SpellConstants.Heroism_Greater,
            SpellConstants.Suggestion_Mass,
            SpellConstants.SymbolOfPersuasion)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":7",
            SpellConstants.HoldPerson_Mass,
            SpellConstants.Insanity,
            SpellConstants.PowerWordBlind,
            SpellConstants.SymbolOfStunning)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":8",
            SpellConstants.Antipathy,
            SpellConstants.Binding,
            SpellConstants.CharmMonster_Mass,
            SpellConstants.Demand,
            SpellConstants.OttosIrresistibleDance,
            SpellConstants.PowerWordStun,
            SpellConstants.SymbolOfInsanity,
            SpellConstants.Sympathy)]

        [TestCase(CharacterClassConstants.Schools.Enchantment + ":9",
            SpellConstants.DominateMonster,
            SpellConstants.HoldMonster_Mass,
            SpellConstants.PowerWordKill)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":0",
            SpellConstants.DancingLights,
            SpellConstants.Flare,
            SpellConstants.Light,
            SpellConstants.RayOfFrost)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":1",
            SpellConstants.BurningHands,
            SpellConstants.TensersFloatingDisk,
            SpellConstants.MagicMissile,
            SpellConstants.ShockingGrasp)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":2",
            SpellConstants.ContinualFlame,
            SpellConstants.Darkness,
            SpellConstants.FlamingSphere,
            SpellConstants.GustOfWind,
            SpellConstants.ScorchingRay,
            SpellConstants.Shatter)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":3",
            SpellConstants.Daylight,
            SpellConstants.Fireball,
            SpellConstants.LightningBolt,
            SpellConstants.LeomundsTinyHut,
            SpellConstants.WindWall)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":4",
            SpellConstants.FireShield,
            SpellConstants.IceStorm,
            SpellConstants.OtilukesResilientSphere,
            SpellConstants.Shout,
            SpellConstants.WallOfFire,
            SpellConstants.WallOfIce)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":5",
            SpellConstants.ConeOfCold,
            SpellConstants.BigbysInterposingHand,
            SpellConstants.Sending,
            SpellConstants.WallOfForce)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":6",
            SpellConstants.ChainLightning,
            SpellConstants.Contingency,
            SpellConstants.BigbysForcefulHand,
            SpellConstants.OtilukesFreezingSphere)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":7",
            SpellConstants.DelayedBlastFireball,
            SpellConstants.Forcecage,
            SpellConstants.BigbysGraspingHand,
            SpellConstants.MordenkainensSword,
            SpellConstants.PrismaticSpray)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":8",
            SpellConstants.BigbysClenchedFist,
            SpellConstants.PolarRay,
            SpellConstants.Shout_Greater,
            SpellConstants.Sunburst,
            SpellConstants.OtilukesTelekineticSphere)]

        [TestCase(CharacterClassConstants.Schools.Evocation + ":9",
            SpellConstants.BigbysCrushingHand,
            SpellConstants.MeteorSwarm)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":0", SpellConstants.GhostSound)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":1",
            SpellConstants.ColorSpray,
            SpellConstants.DisguiseSelf,
            SpellConstants.NystulsMagicAura,
            SpellConstants.SilentImage,
            SpellConstants.Ventriloquism)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":2",
            SpellConstants.Blur,
            SpellConstants.HypnoticPattern,
            SpellConstants.Invisibility,
            SpellConstants.MagicMouth,
            SpellConstants.MinorImage,
            SpellConstants.MirrorImage,
            SpellConstants.Misdirection,
            SpellConstants.LeomundsTrap)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":3",
            SpellConstants.Displacement,
            SpellConstants.IllusoryScript,
            SpellConstants.InvisibilitySphere,
            SpellConstants.MajorImage)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":4",
            SpellConstants.HallucinatoryTerrain,
            SpellConstants.IllusoryWall,
            SpellConstants.Invisibility_Greater,
            SpellConstants.PhantasmalKiller,
            SpellConstants.RainbowPattern,
            SpellConstants.ShadowConjuration)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":5",
            SpellConstants.Dream,
            SpellConstants.FalseVision,
            SpellConstants.MirageArcana,
            SpellConstants.Nightmare,
            SpellConstants.PersistentImage,
            SpellConstants.Seeming,
            SpellConstants.ShadowEvocation)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":6",
            SpellConstants.Mislead,
            SpellConstants.PermanentImage,
            SpellConstants.ProgrammedImage,
            SpellConstants.ShadowWalk,
            SpellConstants.Veil)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":7",
            SpellConstants.Invisibility_Mass,
            SpellConstants.ProjectImage,
            SpellConstants.ShadowConjuration_Greater,
            SpellConstants.Simulacrum)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":8",
            SpellConstants.ScintillatingPattern,
            SpellConstants.Screen,
            SpellConstants.ShadowEvocation_Greater)]

        [TestCase(CharacterClassConstants.Schools.Illusion + ":9",
            SpellConstants.Shades,
            SpellConstants.Weird)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":0",
            SpellConstants.DisruptUndead,
            SpellConstants.TouchOfFatigue)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":1",
            SpellConstants.CauseFear,
            SpellConstants.ChillTouch,
            SpellConstants.RayOfEnfeeblement)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":2",
            SpellConstants.BlindnessDeafness,
            SpellConstants.CommandUndead,
            SpellConstants.FalseLife,
            SpellConstants.GhoulTouch,
            SpellConstants.Scare,
            SpellConstants.SpectralHand)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":3",
            SpellConstants.GentleRepose,
            SpellConstants.HaltUndead,
            SpellConstants.RayOfExhaustion,
            SpellConstants.VampiricTouch)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":4",
            SpellConstants.AnimateDead,
            SpellConstants.BestowCurse,
            SpellConstants.Contagion,
            SpellConstants.Enervation,
            SpellConstants.Fear)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":5",
            SpellConstants.Blight,
            SpellConstants.MagicJar,
            SpellConstants.SymbolOfPain,
            SpellConstants.WavesOfFatigue)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":6",
            SpellConstants.CircleOfDeath,
            SpellConstants.CreateUndead,
            SpellConstants.Eyebite,
            SpellConstants.SymbolOfFear,
            SpellConstants.UndeathToDeath)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":7",
            SpellConstants.ControlUndead,
            SpellConstants.FingerOfDeath,
            SpellConstants.SymbolOfWeakness,
            SpellConstants.WavesOfExhaustion)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":8",
            SpellConstants.Clone,
            SpellConstants.CreateGreaterUndead,
            SpellConstants.HorridWilting,
            SpellConstants.SymbolOfDeath)]

        [TestCase(CharacterClassConstants.Schools.Necromancy + ":9",
            SpellConstants.AstralProjection,
            SpellConstants.EnergyDrain,
            SpellConstants.SoulBind,
            SpellConstants.WailOfTheBanshee)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":0",
            SpellConstants.MageHand,
            SpellConstants.Mending,
            SpellConstants.Message,
            SpellConstants.OpenClose)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":1",
            SpellConstants.AnimateRope,
            SpellConstants.EnlargePerson,
            SpellConstants.Erase,
            SpellConstants.ExpeditiousRetreat,
            SpellConstants.FeatherFall,
            SpellConstants.Jump,
            SpellConstants.MagicWeapon,
            SpellConstants.ReducePerson)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":2",
            SpellConstants.AlterSelf,
            SpellConstants.BearsEndurance,
            SpellConstants.BullsStrength,
            SpellConstants.CatsGrace,
            SpellConstants.Darkvision,
            SpellConstants.EaglesSplendor,
            SpellConstants.FoxsCunning,
            SpellConstants.Knock,
            SpellConstants.Levitate,
            SpellConstants.OwlsWisdom,
            SpellConstants.Pyrotechnics,
            SpellConstants.RopeTrick,
            SpellConstants.SpiderClimb,
            SpellConstants.WhisperingWind)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":3",
            SpellConstants.Blink,
            SpellConstants.FlameArrow,
            SpellConstants.Fly,
            SpellConstants.GaseousForm,
            SpellConstants.Haste,
            SpellConstants.KeenEdge,
            SpellConstants.MagicWeapon_Greater,
            SpellConstants.SecretPage,
            SpellConstants.ShrinkItem,
            SpellConstants.Slow,
            SpellConstants.WaterBreathing)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":4",
            SpellConstants.EnlargePerson_Mass,
            SpellConstants.RarysMnemonicEnhancer,
            SpellConstants.Polymorph,
            SpellConstants.ReducePerson_Mass,
            SpellConstants.StoneShape)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":5",
            SpellConstants.AnimalGrowth,
            SpellConstants.Fabricate,
            SpellConstants.OverlandFlight,
            SpellConstants.Passwall,
            SpellConstants.Telekinesis,
            SpellConstants.TransmuteMudToRock,
            SpellConstants.TransmuteRockToMud)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":6",
            SpellConstants.BearsEndurance_Mass,
            SpellConstants.BullsStrength_Mass,
            SpellConstants.CatsGrace_Mass,
            SpellConstants.ControlWater,
            SpellConstants.Disintegrate,
            SpellConstants.EaglesSplendor_Mass,
            SpellConstants.FleshToStone,
            SpellConstants.FoxsCunning_Mass,
            SpellConstants.MordenkainensLucubration,
            SpellConstants.MoveEarth,
            SpellConstants.OwlsWisdom_Mass,
            SpellConstants.StoneToFlesh,
            SpellConstants.TensersTransformation)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":7",
            SpellConstants.ControlWeather,
            SpellConstants.EtherealJaunt,
            SpellConstants.ReverseGravity,
            SpellConstants.Statue)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":8",
            SpellConstants.IronBody,
            SpellConstants.PolymorphAnyObject,
            SpellConstants.TemporalStasis)]

        [TestCase(CharacterClassConstants.Schools.Transmutation + ":9",
            SpellConstants.Etherealness,
            SpellConstants.Shapechange,
            SpellConstants.TimeStop)]

        [TestCase(CharacterClassConstants.Wizard + ":0",
            SpellConstants.AcidSplash,
            SpellConstants.Resistance,
            SpellConstants.DetectPoison,
            SpellConstants.DetectMagic,
            SpellConstants.ReadMagic,
            SpellConstants.Daze,
            SpellConstants.DancingLights,
            SpellConstants.Flare,
            SpellConstants.Light,
            SpellConstants.RayOfFrost,
            SpellConstants.GhostSound,
            SpellConstants.DisruptUndead,
            SpellConstants.TouchOfFatigue,
            SpellConstants.MageHand,
            SpellConstants.Mending,
            SpellConstants.Message,
            SpellConstants.OpenClose,
            SpellConstants.ArcaneMark,
            SpellConstants.Prestidigitation)]

        [TestCase(CharacterClassConstants.Wizard + ":1",
            SpellConstants.Alarm,
            SpellConstants.EndureElements,
            SpellConstants.HoldPortal,
            SpellConstants.ProtectionFromChaos,
            SpellConstants.ProtectionFromEvil,
            SpellConstants.ProtectionFromGood,
            SpellConstants.ProtectionFromLaw,
            SpellConstants.Shield,
            SpellConstants.Grease,
            SpellConstants.MageArmor,
            SpellConstants.Mount,
            SpellConstants.ObscuringMist,
            SpellConstants.SummonMonsterI,
            SpellConstants.UnseenServant,
            SpellConstants.ComprehendLanguages,
            SpellConstants.DetectSecretDoors,
            SpellConstants.DetectUndead,
            SpellConstants.Identify,
            SpellConstants.TrueStrike,
            SpellConstants.CharmPerson,
            SpellConstants.Hypnotism,
            SpellConstants.Sleep,
            SpellConstants.BurningHands,
            SpellConstants.TensersFloatingDisk,
            SpellConstants.MagicMissile,
            SpellConstants.ShockingGrasp,
            SpellConstants.ColorSpray,
            SpellConstants.DisguiseSelf,
            SpellConstants.NystulsMagicAura,
            SpellConstants.SilentImage,
            SpellConstants.Ventriloquism,
            SpellConstants.CauseFear,
            SpellConstants.ChillTouch,
            SpellConstants.RayOfEnfeeblement,
            SpellConstants.AnimateRope,
            SpellConstants.EnlargePerson,
            SpellConstants.Erase,
            SpellConstants.ExpeditiousRetreat,
            SpellConstants.FeatherFall,
            SpellConstants.Jump,
            SpellConstants.MagicWeapon,
            SpellConstants.ReducePerson)]

        [TestCase(CharacterClassConstants.Wizard + ":2",
            SpellConstants.ArcaneLock,
            SpellConstants.ObscureObject,
            SpellConstants.ProtectionFromArrows,
            SpellConstants.ResistEnergy,
            SpellConstants.MelfsAcidArrow,
            SpellConstants.FogCloud,
            SpellConstants.Glitterdust,
            SpellConstants.SummonMonsterII,
            SpellConstants.SummonSwarm,
            SpellConstants.Web,
            SpellConstants.DetectThoughts,
            SpellConstants.LocateObject,
            SpellConstants.SeeInvisibility,
            SpellConstants.DazeMonster,
            SpellConstants.TashasHideousLaughter,
            SpellConstants.TouchOfIdiocy,
            SpellConstants.ContinualFlame,
            SpellConstants.Darkness,
            SpellConstants.FlamingSphere,
            SpellConstants.GustOfWind,
            SpellConstants.ScorchingRay,
            SpellConstants.Shatter,
            SpellConstants.Blur,
            SpellConstants.HypnoticPattern,
            SpellConstants.Invisibility,
            SpellConstants.MagicMouth,
            SpellConstants.MinorImage,
            SpellConstants.MirrorImage,
            SpellConstants.Misdirection,
            SpellConstants.LeomundsTrap,
            SpellConstants.BlindnessDeafness,
            SpellConstants.CommandUndead,
            SpellConstants.FalseLife,
            SpellConstants.GhoulTouch,
            SpellConstants.Scare,
            SpellConstants.SpectralHand,
            SpellConstants.AlterSelf,
            SpellConstants.BearsEndurance,
            SpellConstants.BullsStrength,
            SpellConstants.CatsGrace,
            SpellConstants.Darkvision,
            SpellConstants.EaglesSplendor,
            SpellConstants.FoxsCunning,
            SpellConstants.Knock,
            SpellConstants.Levitate,
            SpellConstants.OwlsWisdom,
            SpellConstants.Pyrotechnics,
            SpellConstants.RopeTrick,
            SpellConstants.SpiderClimb,
            SpellConstants.WhisperingWind)]

        [TestCase(CharacterClassConstants.Wizard + ":3",
            SpellConstants.DispelMagic,
            SpellConstants.ExplosiveRunes,
            SpellConstants.MagicCircleAgainstEvil,
            SpellConstants.MagicCircleAgainstChaos,
            SpellConstants.MagicCircleAgainstGood,
            SpellConstants.MagicCircleAgainstLaw,
            SpellConstants.Nondetection,
            SpellConstants.ProtectionFromEnergy,
            SpellConstants.PhantomSteed,
            SpellConstants.SepiaSnakeSigil,
            SpellConstants.SleetStorm,
            SpellConstants.StinkingCloud,
            SpellConstants.SummonMonsterIII,
            SpellConstants.ArcaneSight,
            SpellConstants.ClairaudienceClairvoyance,
            SpellConstants.Tongues,
            SpellConstants.DeepSlumber,
            SpellConstants.Heroism,
            SpellConstants.HoldPerson,
            SpellConstants.Rage,
            SpellConstants.Suggestion,
            SpellConstants.Daylight,
            SpellConstants.Fireball,
            SpellConstants.LightningBolt,
            SpellConstants.LeomundsTinyHut,
            SpellConstants.WindWall,
            SpellConstants.Displacement,
            SpellConstants.IllusoryScript,
            SpellConstants.InvisibilitySphere,
            SpellConstants.MajorImage,
            SpellConstants.GentleRepose,
            SpellConstants.HaltUndead,
            SpellConstants.RayOfExhaustion,
            SpellConstants.VampiricTouch,
            SpellConstants.Blink,
            SpellConstants.FlameArrow,
            SpellConstants.Fly,
            SpellConstants.GaseousForm,
            SpellConstants.Haste,
            SpellConstants.KeenEdge,
            SpellConstants.MagicWeapon_Greater,
            SpellConstants.SecretPage,
            SpellConstants.ShrinkItem,
            SpellConstants.Slow,
            SpellConstants.WaterBreathing)]

        [TestCase(CharacterClassConstants.Wizard + ":4",
            SpellConstants.DimensionalAnchor,
            SpellConstants.FireTrap,
            SpellConstants.GlobeOfInvulnerability_Lesser,
            SpellConstants.RemoveCurse,
            SpellConstants.Stoneskin,
            SpellConstants.EvardsBlackTentacles,
            SpellConstants.DimensionDoor,
            SpellConstants.MinorCreation,
            SpellConstants.LeomundsSecureShelter,
            SpellConstants.SolidFog,
            SpellConstants.SummonMonsterIV,
            SpellConstants.ArcaneEye,
            SpellConstants.DetectScrying,
            SpellConstants.LocateCreature,
            SpellConstants.Scrying,
            SpellConstants.CharmMonster,
            SpellConstants.Confusion,
            SpellConstants.CrushingDespair,
            SpellConstants.Geas_Lesser,
            SpellConstants.FireShield,
            SpellConstants.IceStorm,
            SpellConstants.OtilukesResilientSphere,
            SpellConstants.Shout,
            SpellConstants.WallOfFire,
            SpellConstants.WallOfIce,
            SpellConstants.HallucinatoryTerrain,
            SpellConstants.IllusoryWall,
            SpellConstants.Invisibility_Greater,
            SpellConstants.PhantasmalKiller,
            SpellConstants.RainbowPattern,
            SpellConstants.ShadowConjuration,
            SpellConstants.AnimateDead,
            SpellConstants.BestowCurse,
            SpellConstants.Contagion,
            SpellConstants.Enervation,
            SpellConstants.Fear,
            SpellConstants.EnlargePerson_Mass,
            SpellConstants.RarysMnemonicEnhancer,
            SpellConstants.Polymorph,
            SpellConstants.ReducePerson_Mass,
            SpellConstants.StoneShape)]

        [TestCase(CharacterClassConstants.Wizard + ":5",
            SpellConstants.BreakEnchantment,
            SpellConstants.Dismissal,
            SpellConstants.MordenkainensPrivateSanctum,
            SpellConstants.Cloudkill,
            SpellConstants.MordenkainensFaithfulHound,
            SpellConstants.MajorCreation,
            SpellConstants.PlanarBinding_Lesser,
            SpellConstants.LeomundsSecretChest,
            SpellConstants.SummonMonsterV,
            SpellConstants.Teleport,
            SpellConstants.WallOfStone,
            SpellConstants.ContactOtherPlane,
            SpellConstants.PryingEyes,
            SpellConstants.RarysTelepathicBond,
            SpellConstants.DominatePerson,
            SpellConstants.Feeblemind,
            SpellConstants.HoldMonster,
            SpellConstants.MindFog,
            SpellConstants.SymbolOfSleep,
            SpellConstants.ConeOfCold,
            SpellConstants.BigbysInterposingHand,
            SpellConstants.Sending,
            SpellConstants.WallOfForce,
            SpellConstants.Dream,
            SpellConstants.FalseVision,
            SpellConstants.MirageArcana,
            SpellConstants.Nightmare,
            SpellConstants.PersistentImage,
            SpellConstants.Seeming,
            SpellConstants.ShadowEvocation,
            SpellConstants.Blight,
            SpellConstants.MagicJar,
            SpellConstants.SymbolOfPain,
            SpellConstants.WavesOfFatigue,
            SpellConstants.AnimalGrowth,
            SpellConstants.Fabricate,
            SpellConstants.OverlandFlight,
            SpellConstants.Passwall,
            SpellConstants.Telekinesis,
            SpellConstants.TransmuteMudToRock,
            SpellConstants.TransmuteRockToMud,
            SpellConstants.Permanency)]

        [TestCase(CharacterClassConstants.Wizard + ":6",
            SpellConstants.AntimagicField,
            SpellConstants.DispelMagic_Greater,
            SpellConstants.GlobeOfInvulnerability,
            SpellConstants.GuardsAndWards,
            SpellConstants.Repulsion,
            SpellConstants.AcidFog,
            SpellConstants.PlanarBinding,
            SpellConstants.SummonMonsterVI,
            SpellConstants.WallOfIron,
            SpellConstants.AnalyzeDweomer,
            SpellConstants.LegendLore,
            SpellConstants.TrueSeeing,
            SpellConstants.GeasQuest,
            SpellConstants.Heroism_Greater,
            SpellConstants.Suggestion_Mass,
            SpellConstants.SymbolOfPersuasion,
            SpellConstants.ChainLightning,
            SpellConstants.Contingency,
            SpellConstants.BigbysForcefulHand,
            SpellConstants.OtilukesFreezingSphere,
            SpellConstants.Mislead,
            SpellConstants.PermanentImage,
            SpellConstants.ProgrammedImage,
            SpellConstants.ShadowWalk,
            SpellConstants.Veil,
            SpellConstants.CircleOfDeath,
            SpellConstants.CreateUndead,
            SpellConstants.Eyebite,
            SpellConstants.SymbolOfFear,
            SpellConstants.UndeathToDeath,
            SpellConstants.BearsEndurance_Mass,
            SpellConstants.BullsStrength_Mass,
            SpellConstants.CatsGrace_Mass,
            SpellConstants.ControlWater,
            SpellConstants.Disintegrate,
            SpellConstants.EaglesSplendor_Mass,
            SpellConstants.FleshToStone,
            SpellConstants.FoxsCunning_Mass,
            SpellConstants.MordenkainensLucubration,
            SpellConstants.MoveEarth,
            SpellConstants.OwlsWisdom_Mass,
            SpellConstants.StoneToFlesh,
            SpellConstants.TensersTransformation)]

        [TestCase(CharacterClassConstants.Wizard + ":7",
            SpellConstants.Banishment,
            SpellConstants.Sequester,
            SpellConstants.SpellTurning,
            SpellConstants.DrawmijsInstantSummons,
            SpellConstants.MordenkainensMagnificentMansion,
            SpellConstants.PhaseDoor,
            SpellConstants.PlaneShift,
            SpellConstants.SummonMonsterVII,
            SpellConstants.Teleport_Greater,
            SpellConstants.TeleportObject,
            SpellConstants.ArcaneSight_Greater,
            SpellConstants.Scrying_Greater,
            SpellConstants.Vision,
            SpellConstants.HoldPerson_Mass,
            SpellConstants.Insanity,
            SpellConstants.PowerWordBlind,
            SpellConstants.SymbolOfStunning,
            SpellConstants.DelayedBlastFireball,
            SpellConstants.Forcecage,
            SpellConstants.BigbysGraspingHand,
            SpellConstants.MordenkainensSword,
            SpellConstants.PrismaticSpray,
            SpellConstants.Invisibility_Mass,
            SpellConstants.ProjectImage,
            SpellConstants.ShadowConjuration_Greater,
            SpellConstants.Simulacrum,
            SpellConstants.ControlUndead,
            SpellConstants.FingerOfDeath,
            SpellConstants.SymbolOfWeakness,
            SpellConstants.WavesOfExhaustion,
            SpellConstants.ControlWeather,
            SpellConstants.EtherealJaunt,
            SpellConstants.ReverseGravity,
            SpellConstants.Statue,
            SpellConstants.LimitedWish)]

        [TestCase(CharacterClassConstants.Wizard + ":8",
            SpellConstants.DimensionalLock,
            SpellConstants.MindBlank,
            SpellConstants.PrismaticWall,
            SpellConstants.ProtectionFromSpells,
            SpellConstants.IncendiaryCloud,
            SpellConstants.Maze,
            SpellConstants.PlanarBinding_Greater,
            SpellConstants.SummonMonsterVIII,
            SpellConstants.TrapTheSoul,
            SpellConstants.DiscernLocation,
            SpellConstants.MomentOfPrescience,
            SpellConstants.PryingEyes_Greater,
            SpellConstants.Antipathy,
            SpellConstants.Binding,
            SpellConstants.CharmMonster_Mass,
            SpellConstants.Demand,
            SpellConstants.OttosIrresistibleDance,
            SpellConstants.PowerWordStun,
            SpellConstants.SymbolOfInsanity,
            SpellConstants.Sympathy,
            SpellConstants.BigbysClenchedFist,
            SpellConstants.PolarRay,
            SpellConstants.Shout_Greater,
            SpellConstants.Sunburst,
            SpellConstants.OtilukesTelekineticSphere,
            SpellConstants.ScintillatingPattern,
            SpellConstants.Screen,
            SpellConstants.ShadowEvocation_Greater,
            SpellConstants.Clone,
            SpellConstants.CreateGreaterUndead,
            SpellConstants.HorridWilting,
            SpellConstants.SymbolOfDeath,
            SpellConstants.IronBody,
            SpellConstants.PolymorphAnyObject,
            SpellConstants.TemporalStasis)]

        [TestCase(CharacterClassConstants.Wizard + ":9",
            SpellConstants.Freedom,
            SpellConstants.Imprisonment,
            SpellConstants.MordenkainensDisjunction,
            SpellConstants.PrismaticSphere,
            SpellConstants.Gate,
            SpellConstants.Refuge,
            SpellConstants.SummonMonsterIX,
            SpellConstants.TeleportationCircle,
            SpellConstants.Foresight,
            SpellConstants.DominateMonster,
            SpellConstants.HoldMonster_Mass,
            SpellConstants.PowerWordKill,
            SpellConstants.BigbysCrushingHand,
            SpellConstants.MeteorSwarm,
            SpellConstants.Shades,
            SpellConstants.Weird,
            SpellConstants.AstralProjection,
            SpellConstants.EnergyDrain,
            SpellConstants.SoulBind,
            SpellConstants.WailOfTheBanshee,
            SpellConstants.Etherealness,
            SpellConstants.Shapechange,
            SpellConstants.TimeStop,
            SpellConstants.Wish)]
        public override void AssertCollection(string name, params string[] collection)
        {
            base.AssertCollection(name, collection);
        }
    }
}
