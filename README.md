# MG5
## Devlog
1. NavMesh vs. Physics

I would use a NavMesh in a strategy game like League of Legends because players click a destination and expect characters to find routes around obstacles. In Rocket League, I would use physics because players control how cars accelerate, jump, and use momentum to hit the ball through the air.

2. BirdManager For Loop

Each frame, the loop checks all six birds in the array, starting at index zero and ending at index five. `Vector3.Distance` measures the straight-line distance between each bird and the Pudu in three dimensions. If birds are three units away or closer, they all run away at the same time.

## Open-Source Assets
- [Quirky animal 3D models](https://assetstore.unity.com/packages/3d/characters/animals/quirky-series-free-animals-pack-178235)
- [Mountain fantasy environment models](https://www.fab.com/listings/60487a72-3f20-4bb2-aa78-247ed1582656)
