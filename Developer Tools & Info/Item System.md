## Something Info 
> "Idk, don't ask. This section needs to be re-named and re-formatted, this is just a draft." - Jello
- [Back to Table of Contents](https://github.com/ReignofYharimTeam/Reign-of-Yharim/tree/JelloBeanz#table-of-contents-for-developer-tools--info)

This guide page was provided by <a href="https://github.com/epicnuss55" target="_blank">@epicnuss55</a>



# Item System
The new Item system relies on mainly on the ability for items to be stacked. The way this is set up is that Items are incapable of doing a whole lot on their own. The `itemStack` class is the main `backend`, the `ItemObject` abstract class is mainly used as a blueprint for item construction. The way items are spawned into the world is by first having them be instantiated as `ItemStack`'s, an `ItemObject` game object is set as a parameter for the `ItemStack`'s creation. The item will always start out with an internal state set to `State.Ground`, which just means the item acts as a dropped item, this is intentional and probably will not be changed until the save/load system is implemented. The item can be so far just picked and used when selected.

The item system is heavily inspired by the way most Minecraft modding API's have been made, save for the registry system. Originally, the registry system was planned, but using prefab's and game object's ended up seeming more simple, therefore I opted to use that for the `ItemStack` creation system.

# What is an "`ItemStack`"?
In short, an item stack is an object that stores the size of a stack of items. Similar to how Terraria or Minecraft can have multiple items in one singular item slot, an `ItemStack`, in the simplest terms, just stores the number of items in a singular stack as an unsigned integer.

The `ItemStack` also allows for easier use for writing up the "item state machine", which in simple terms is what the item currently is (item dropped in the world somewhere, item in the player's inventory, and item in the player's hand). I won't go into the details here as it's decently complicated, but this is mainly a pro for me, the writer of the `ItemStack` code.

One slight limitation is the need to have an `ItemStack` specifically for empty item stacks, let's say in an inventory slot, there's no item, what do I put there? An empty item stack! This is a large limitation, as it can eat up memory, but I've opted into referencing a single item stack with a bunch of pre-set properties as the empty item stack, this should be a good enough solution to prevent any lag.

## For the item creator
It is important to note that the item system is by no means finished, and chances are, it will take a few more days of tedious development before it would even be close to being finished, especially with the way the inventory UI is planned. To create a new item, you must follow the steps in order;
1. Create a new script and then have the script extend `ItemObject`
2. Create a new game object, this will be your prefab for the item itself
3. Add the script as a component to your prefab
4. Code up what functionality you want
5. Select your `SpriteRenderer`, this is for the positioning for how you want Jacob Bryson, consider putting the `SpriteRenderer` in the prefab (currently the item being dropped on the ground and item sprite in the inventory pulls from the same source, this will be changed)
6. Store your prefab. The `ItemObject` will be instantiated, there is no need to have it constantly loaded
7. To create your item in the world, use:
`ItemStack.createItemStack(GameObject itemPrefab, uint signedValue, Vector2 pos, Vector2 vel)`
where `itemPrefab` is the prefab, `signedValue` is the starting size of the item stack, `pos` is the position in where in the world the item stack will spawn, and `vel` being the starting velocity of the item stack.
