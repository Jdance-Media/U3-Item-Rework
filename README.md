![Banner](https://i.imgur.com/n95r2sd.png)

# U3 Item Rework

This is a modified version of Unturned based upon the [U3-SDK](https://github.com/SmartlyDressedGames/U3-SDK) by Smartly Dressed Games (SDG). This project is not affiliated with Smartly Dressed Games or Unturned and we acknowledge that Unturned® is a registered trademark or trademark of Smartly Dressed Games Ltd. in the United States, Canada, and other countries.

U3 Item Rework (U3I) is a working concept of deprecating the vanilla behaviour of identifying items by a 16-bit legacy ID. These identifiers required mod developers them pick them by hand, causing unintentional conflicts between assets. Alongside that, U3I has replaced the item state system that relied raw byte arrays, instead opting for more elegant typed classes.

## Key Features & Differences

- Item assets no longer require a legacy ID to work in-game. Item asset definitions will properly load with only the GUID as the identifier. Legacy IDs are optional, but the vanilla assets and older mods should keep them to avoid breaking references from other assets or mods.
- Item states no longer rely on raw byte arrays and hand-counted offsets. Each state type has its own class that inherits `IItemState`. While field and method signatures are kept for plugins, byte array state fields are now intended to be a read-only mirror.
- Asset references are now kept within states, so they work for any item that has a proper GUID. This also allows for plugins to easily fetch assets contained within states.
- New NetMethods and methods have been added that have asset references and typed item states as parameters. The original signatures have been kept and most will forward to the new methods.
- Savedata files have been changed to store GUIDs and the new typed item states. This includes inventory, clothing, barricades, and vehicles.

## Backwards Compatibility

Older assets and save files will work on this new version of the game. Plugins have most (if not all) method and field signatures kept from the upstream version of the game. Plugins will have to deal with some assets no longer having legacy IDs and older byte array states being considered a read-only mirror (despite having modifiers that allow it). 

Obsolete members with attribute messages such as "Marked for removal" are intended to be removed at some point. The plan would be to change the access modifiers on these initially so newer plugins cannot compile while using methods that will be removed in the near future. The timeline of what members would be removed is to be decided.

## Status & Stability

Running the game in the editor, loading assets, giving items via command, and playing briefly in singleplayer have been tested. A dedicated server has yet to be tested. Economy skin tables are still keyed by legacy ID, and exports from Tyler's "MoltonMontro" Cargo project have not been updated. Breaking changes could occur on this fork during refactors or reevaluating approaches.

## Contributors

This is one of my own passion projects. Much of the work you've seen and will see is done manually and within my own time. While this project is under the same licensing as the original U3-SDK, I'd prefer it if I'm given the time needed to continue this, rather than forking this and assigning an LLM to do the work. 

If you do submit a pull request to this particular repo, keep in mind that everything should be done in a manner similar to the original game developer. With some obvious exceptions (Nelson wasn't always experienced). Also ensure that backwards compatibility is maintained to a reasonable degree.

## Credits

I went quiet in some communities while working on this. I needed to do something meaningful and important (BlazingFlame could have done this better though). So, some random credits:

- Nelson Sexton. For creating Unturned and being willing to allow us to modify his baby. Not to mention over a decade of dedication to the game far past industry expectations.
- Tyler "MoltonMontro". For supporting the entire community since 2019. Contributing to the wiki(s), documentation, and so much more.
- BlazingFlame (Daniel). For dealing with my antics and answering my questions despite me being a nuisance.
- Glitched & Paradox. For being very supportive in terms of this project.
- Cucuycharles, Flodo, CPL, Karma, MCrow, Soer, TheAtomicLogic, Willy Billy, Hussain, August, Spebby, and many others.
