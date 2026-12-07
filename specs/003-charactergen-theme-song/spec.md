# Feature Specification: DnDGen.CharacterGen Theme Song

**Feature Branch**: `speckit-readme-theme-song`

**Created**: 2026-12-04

**Status**: Implemented

**Input**: User description: "Generate the CharacterGen theme song", following the rules in
DnDGen/.github, with DnDGen.CreatureGen's spec 002 as the example.

## Clarifications

### Session 2026-12-04

Answered from DnDGen/.github's theme-song README and DnDGen.CreatureGen's spec 002, which settled
the same questions. The maintainer hasn't reviewed them yet.

- Q: Which genre? → A: A troubadour ballad, the genre and area ("one hero's story") the
  Soundtrack Plan proposes for CharacterGen. **The Plan calls it a proposal, so the maintainer
  confirms it.**
- Q: Which language? → A: English, plain words, like Stress, RollGen, TreasureGen, CreatureGen, and
  Web, with the leitmotif the only other language. **Also the maintainer's to confirm.**
- Q: Does it carry a leitmotif? → A: Yes. CharacterGen is a generator, so its song brings back its
  leitmotif from the main theme, *Erchant Grace*, "a name or a title". The README's characters
  have no names, so the troubadour sings of a hero with this name, and the name is the refrain.
- Q: Where do the lyrics come from? → A: CharacterGen's README as it is after spec 002, sung as
  words, never as code. The greeting, the refrain (the leitmotif and its promise), and the
  sign-off are the only lines not from the README.
- Q: Rhyme? → A: Yes: four-line verses, the second and fourth lines rhyming, the English ballad's
  stanza. This is a genre choice, unlike the Nordic folk and chant songs, which don't rhyme.
- Q: Where does the song live? → A: `docs/theme-song/README.md`, with its album art, sources, and
  update procedure, following CreatureGen's record and tests.
- Q: How are the first drafts made? → A: Fresh generations that Sample the main theme's "Rogante
  Marendor" snippet, 3:00.0 to 3:17.1, with Variety all the way down. The take that merges is v1.

## User Scenarios & Testing *(mandatory)*

### User Story 1 - A listener finds and hears the song (Priority: P1)

As someone reading CharacterGen's README, on GitHub or NuGet, I expect a Theme Song badge beside the
build badge and a Theme Song section at the end, both linking to the song on Suno, and the section
linking to the song's record.

### User Story 2 - The song stays in step with the README (Priority: P1)

As the maintainer, if a README change rewords or removes a phrase the song quotes, I expect the
build to fail and list each phrase, and the record to tell me how to update the song.

### User Story 3 - The record is complete and fits Suno (Priority: P2)

As the maintainer making the song in Suno, I expect the record's Title, Style, and Lyrics to each
be one code block within Suno's limits (80, 1,000, and 5,000 characters), every lyric line to have
a source, and the album art to exist and link to the same song.

### Edge Cases

- **Before the song is generated**: There is no Suno link yet, so the link tests fail until the
  maintainer generates the song and adds it. That is the signal that the feature isn't done.
- **Repeated lines**: A line sung more than once needs one Sources row, where it is first sung.
- **Not from the README**: A Sources row starting "Not from the README:" quotes nothing.

## Requirements *(mandatory)*

- **FR-001**: The record MUST have, in order, the sections Updating, Title, Style, Lyrics, Sources,
  Suno Notes, and Album Art, none empty.
- **FR-002**: Title, Style, and Lyrics MUST each be one code block within Suno's limits.
- **FR-003**: The Sources table MUST have one row per distinct lyric line, in the order first
  sung, and every phrase it quotes MUST be in the README.
- **FR-004**: The record and the README MUST link to the same, single song on Suno, and the album
  art MUST exist and link to it.
- **FR-005**: The README MUST have a Theme Song badge beside the build badge and a Theme Song
  section at the end that links to the record; every README link MUST be absolute.
- **FR-006**: The organization's Soundtrack Plan and soundtrack table MUST link to the song, by
  the maintainer's own pull request to DnDGen/.github.

## Success Criteria *(mandatory)*

- **SC-001**: Every new test passes once the maintainer adds the Suno link.
- **SC-002**: Line and branch coverage of `DnDGen.CharacterGen.dll` doesn't drop (II.2.c
  (CharacterGen)).

## Assumptions

- The tests are CreatureGen's record and README tests, unchanged but for names (I.1).
- No package code changes: the README change ships in the package, so it is a PATCH.
