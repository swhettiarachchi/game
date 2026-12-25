---
name: game-research
description: Research other games, player opinions and official Unity documentation before a Silent Radar system is designed, and record it in DESIGN.md. Use at the start of every studio upgrade step and before building a system that is new to this project.
---

# Game research

1. Write the question first: what must the player feel, and what do we not know?
2. Search with `WebSearch` in standard mode, several questions in one message.
3. Read the best pages with the `web-fetch` agent, up to seven pages in one call. Ask for facts marked liked or disliked, in its own words.
4. For Unity, use the pages of version 6000.3 on docs.unity.com. Note limits for OpenGL ES, because the test phone uses it.
5. Add rows to `DESIGN.md`: finding, source link, what we do. A finding without a decision is not useful.
6. Say which pages did not open, and what is our own guess.

## Common mistakes

- GameSpot, GameRevolution, MobyGames, Gamezebo and GamesBeat refuse the reader. Do not try again; use Wikipedia, WorthPlaying, VideoGamer, Cubed3, GOG, Kotaku, TechRadar.
- Search summaries can be wrong. Do not write a fact as read when only the summary was seen.
- Lists of "best offline games" are often made by machines. Ignore them.
- Take ideas and feelings, never names, maps, stories, sounds or art.

## Final check

Every row has a link and a decision, and the next build step uses at least one of them.
