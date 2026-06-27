# Formula 1 Race Simulator [UNITY]

## The Idea

- I wanted to create a Formula 1 race simulation that focuses on race logic rather than graphics.
- The project simulates a complete race using driver statistics, qualifying, tyre strategies, overtaking, and pit stops.
- Rather than scripting outcomes, the simulation allows each race to produce different results through a combination of driver attributes and controlled randomness.

---

## The Process

- The simulation begins by populating the 2023–2024 Formula 1 driver roster and assigning each driver a random starting tyre compound.
- A qualifying session determines the starting order before the race begins.
- During each lap, lap times are calculated using track averages, driver speed, driver experience, and random variation to produce believable performance differences.
- Gap times are continuously updated, allowing drivers to overtake when they achieve a faster overall race pace.
- Pit stop logic monitors tyre compounds and tyre age, forcing drivers to change tyres at different windows throughout the race.

---

## Features

- 20-driver race simulation
- Driver statistics
- Driver portraits
- Random tyre allocation
- Qualifying simulation
- Dynamic lap time calculation
- Gap time calculation
- Overtaking system
- Pit stop strategy
- Tyre degradation rules
- Live leaderboard updates

---

## Challenges

- Balancing randomness while ensuring driver statistics still influenced results.
- Designing believable lap time calculations using multiple driver attributes.
- Updating driver positions dynamically while maintaining accurate gap times.
- Simulating tyre strategies with different pit windows for Soft, Medium, and Hard compounds.
- Managing multiple gameplay systems that continuously interact throughout the race.

---

## What I Learned

- Designing simulation systems built from multiple interacting rules.
- Combining weighted statistics with controlled randomisation.
- Updating collections and race positions during runtime.
- Translating real-world Formula 1 concepts into software systems.
- Structuring larger gameplay systems into smaller, maintainable components.
