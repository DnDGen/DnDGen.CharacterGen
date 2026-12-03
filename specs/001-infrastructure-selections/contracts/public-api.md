# Public API Contract

CharacterGen's public surface (generators, randomizers, verifier, `CharacterGenModuleLoader`,
models, constants) doesn't change, with one exception:

| Type | Before | After | Version impact |
|---|---|---|---|
| `DnDGen.CharacterGen.Skills.Selectors.RequiredSkillSelection` | `public` | Removed. Replaced by the internal nested `RequiredSkillDataSelection` in `DnDGen.CharacterGen.Selectors.Selections` | MAJOR, covered by 17.0.0 |

It appears in no public signature and isn't in the README, so no consumer reaches it except by
naming it directly. The 17.0.0 release notes say it was removed.

Consumers that load CharacterGen into their own kernel get the new `ICollectionDataSelector<T>`
bindings from `CharacterGenModuleLoader`, as they do from TreasureGen and CreatureGen. Bindings
already in the kernel are left alone (`BindDataSelection` skips them).
