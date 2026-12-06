# Implementation Plan: DnDGen.CharacterGen Theme Song

**Branch**: `speckit-readme-theme-song` | **Date**: 2026-12-04 | **Spec**: [spec.md](spec.md)

## Summary

Record a theme song in `docs/theme-song`: a troubadour ballad, drawn from the README as it is after
spec 002, with Sources that quote it, album art recoloured from the main theme's cover, and tests
that keep the record and the README in step. Add the Theme Song badge to the README once the song
has a Suno link, and a patch for the DnDGen/.github pull request.

## Technical Context

**Language/Version**: C# on `net10.0`. **Dependencies**: NUnit 5 (tests only).
**Testing**: `DnDGen.CharacterGen.Tests.Integration`, which already copies `README.md`, and now
also `docs/**/*.md` and `docs/**/*.png`, to its output.
**Constraints**: Title, Style, and Lyrics within Suno's 80, 1,000, and 5,000 characters.

## Constitution Check

| Label | Check | Result |
|---|---|---|
| I.1 | The record's tests and README tests are CreatureGen's, with CharacterGen's names. | Pass |
| I.2 | No new pattern. | Pass |
| I.3 | No comments added. | Pass |
| II | The record and README tests exist before the song's link does (T003 to T005). | Pass |
| II.1.c | Each rule of the record, and each README requirement, has its own case. | Pass |
| II.2.c (CharacterGen) | No package code changes. | Pass |
| II.3.a | Each test compares a whole list, so a failure shows every missing phrase or section. | Pass |
| II.3.c | The tests read only the build output. | Pass |
| III.1.c | The README gains a Theme Song section; documents derived from it say how they are kept in step (README as contract). | Pass |
| Versioning | PATCH: documentation and tests only, `<Version>` 17.0.2. | Pass |

## Decisions

- **D1: Title.** *The Ballad of Erchant Grace*: the troubadour's song is the hero's ballad, and the
  hero's name is the leitmotif.
- **D2: Voice.** One troubadour sings everything, with no second voice. A second voice was the
  thing Suno dropped in Infrastructure's and CreatureGen's drafts, and a ballad's refrain doesn't
  need one.
- **D3: Verse form.** Four-line rhymed verses (ABCB), the English ballad stanza, with the refrain
  after every verse and the bridge, as the ballad's burden is sung at the end of every stanza (eight
  choruses, the last the final one). The Nordic and chant songs don't rhyme because their genres
  don't; a ballad does.
- **D4: Sources.** Every sung line quotes the README's prose or table text, not its code samples,
  so lines are sung as words. The greeting, the refrain, and the sign-off are the lines not from
  the README.
- **D5: Suno link.** Until the maintainer has one, the record says `TODO_SUNO_LINK` and the README
  has no badge, so the link tests fail. The patch's `SUNO_LINK` is replaced at the same time.
- **D6: Album art.** A scene, like the other songs' covers: the glowing d20 is Erchant Grace, sitting in an armchair in an inn's common room and playing her lute, with a log fire behind her to the right and six figurines of heroes and villains on the mantel. The first, recoloured cover was too plain; a lute with the d20 as its sound hole was ruled out.

## Project Structure

```text
README.md                                                      # Theme Song section (badge after the Suno link)
docs/theme-song/
├── README.md                                                  # the record
├── cover.html, cover.png                                      # album art
└── Cinzel.ttf, Cinzel-OFL.txt                                 # the title font
DnDGen.CharacterGen.Tests.Integration/
├── DnDGen.CharacterGen.Tests.Integration.csproj               # copies docs/** to the output
├── ReadmeTests.cs                                             # the README's theme song tests
└── Docs/ThemeSong/ReadmeTests.cs                              # the record's tests
specs/003-charactergen-theme-song/dndgen-github.patch          # for DnDGen/.github
```
