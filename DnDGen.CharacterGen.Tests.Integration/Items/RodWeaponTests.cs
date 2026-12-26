using DnDGen.Infrastructure.Factories;
using DnDGen.TreasureGen.Items;
using DnDGen.TreasureGen.Items.Magical;
using NUnit.Framework;

namespace DnDGen.CharacterGen.Tests.Integration.Items
{
    [TestFixture]
    public class RodWeaponTests : IntegrationTests
    {
        [TestCase(RodConstants.Alertness, WeaponConstants.LightMace)]
        [TestCase(RodConstants.Flailing, WeaponConstants.DireFlail)]
        [TestCase(RodConstants.LordlyMight, WeaponConstants.LightMace)]
        [TestCase(RodConstants.Python, WeaponConstants.Quarterstaff)]
        [TestCase(RodConstants.ThunderAndLightning, WeaponConstants.LightMace)]
        [TestCase(RodConstants.Viper, WeaponConstants.HeavyMace)]
        [TestCase(RodConstants.Withering, WeaponConstants.LightMace)]
        public void Generate_RodUsedAsAWeapon_IsThatKindOfWeapon(string rod, string weapon)
        {
            var justInTimeFactory = GetNewInstanceOf<JustInTimeFactory>();
            var rodGenerator = justInTimeFactory.Build<MagicalItemGenerator>(ItemTypeConstants.Rod);

            foreach (var power in new[] { PowerConstants.Medium, PowerConstants.Major })
            {
                var item = rodGenerator.Generate(power, rod, "Medium");
                Assert.That(item, Is.InstanceOf<Weapon>(), power);
                Assert.That(item.Name, Is.EqualTo(rod), power);
                Assert.That(item.BaseNames, Does.Contain(weapon), power);
            }
        }
    }
}
