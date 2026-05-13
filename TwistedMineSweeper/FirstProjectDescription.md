# ✏️ First Project Description

## Twisted Mine Sweeper

The idea is to develop a simple mine sweeper game but with some additions. The purpose of the game is to avoid pressing on a bomb, therefore revealing every space that isn't one. If the bad "power up" is revealed without pressing on it, by the empty spaces, it doesn't have to be pressed to win the game. It can be also marked with a flag, or not and just leave it there (to decide later).

Main player features:
- [ ] Select space.
- [ ] Assign a flag to a space to indicate a bomb.

Additions:
- [ ] Bad "power up": Randomly assigned "empty" space (that doesn't have a bomb or a number) that when clicked, changes a number of bombs positions with empty or numbered spaces. Could either be bombs that haven't been flagged OR could change a flagged bomb but it removes the flag and can either change to an empty or numbered space depending on the space it changed to.
- [ ] Good "power up": Randomly assigned "empty" space that when clicked, reveals a certain amount of bombs.


## Code Design:
A space needs to either be assigned as a bomb, a number, empty, or as a "power up". 

The game should first load all spaces and correctly assign them, by randomly placing the bombs, calculating the numbers in each space with the amount of bombs in their surroundings, and placing each power up on an, at first, empty space. I feel like this is better than calculating the number each time a space is pressed. Therefore, it is already calculated and just needs to be revealed.

When an empty space is revealed, it means that there's no bomb around his surroundings. Then, the spaces around should be revealed until it reaches the numbers next to a bomb. This happens by checking the next surrounding space, and if it is already revealed, then skip to the next one. If it wasn't revealed, do the same process. And if it reveals a number, break for that space to not reveal farther than it. This happens until we have the numbers layed out and revealed around the empty surrounded/connected spaces.