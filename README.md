# Project2


Game Description (2-3 paragraphs):

&nbsp;	You are a green alien and your objective is to sell hot dogs to people on earth to make a living. To do this, you drive a Hot Dog Cart with WASD to the goal location, at which point you are able to park your Hot Dog Cart and are given money based on how many "supplies" you have when you park. You start each level with 4 supplies, can carry a max of 7 "supplies" (by collecting supply boxes) and you lose 1 "supply" when you collide with an object. There is no "win" or "lose" condition, but you are trying to get through all 3 levels collecting as much money as you can by the end. My game is engaging because almost all of the sprites and other additions like audio are custom-made, and are catered for the game. Also, the game requires you to navigate past moving obstacles which can add a level of challenge and unpredictability, which is engaging.





Technical Implementation (1-2 paragraphs per requirement):

* Player
  The playerObject consists of a rectangle sprite (to handle rigidbody and collisions) and on top of it are my custom hot dog stand sprites. Attached to the hot dog stand sprite is a green sphere (which is the same sprite as other people objects in this game), and this is technically your "player character". WASD controls movement, Input.GetAxisRaw("Vertical") is used to get W and S movement; and A and D rotate using rotationInput = Input.GetAxisRaw("Horizontal"), then adding the proper transformative commands like MoveRotation and AddForce. Attached to the playerObject as a child is the explosion particle effect, which is triggered on collision -- brown like the supplies that are lost on impact!

  The playerObject also changes sprites based on in-game states! For example, I made custom sprites for the hot dog stand to show how many "hot dogs" are in the tray, corresponding to how much supply you have (ie. 6 supply = 6 hot dogs visible). And I also made a "parking sprite", such that an umbrella / parasol is visible after you trigger the parking button press. You can add store these sprites using spriteRenderer and through using a public list of your sprites that you want to use. I stored my "visible hot dogs stand sprites" in order from least to most hot dogs so that when my "supply" variable increased or decreased by 1, I could just index the following or previous sprite in the list to be rendered.
* Obstacles

&nbsp;	I am grouping together carObject and peopleObject as obstacles, because they share the same scripts, but they are different sprites. carObject is a png of two rectangles I made using google drawings, and the peopleObject is a sphere sprite in Unity. They are both white by nature so that I can use a script to randomize their color, by assigning random RGB values to them at start(). And for when I want them to move, i use a separate patrolScript to set a moveDistance and moveSpeed as a public variable so that I can play around with different combinations of moving cars and people in levels. I set the current location as a variable using the built-in transform functions, then I allow the object to transform upwards, and by comparing that distance to the start location, I can set it to turn 180 degrees upon reaching the set move distance. Then it repeats and that's how it patrols, albeit very simple.

	both object types have rigidbodies and collider2D, but the cars have a static RigidBody because I didn't like how you could push them around with the hot dog cart, when in reality you probably couldn't, but now, the cars push you and you can't push them back if you collide. The people have dynamic rigid bodies, which allows you to push them around if you collide with them for more realism.

* &nbsp;Goal

&nbsp;	the goalObject is a rectangle sprite with a rim consisting of 4 rectangle sprites (like a frame, one rectangle for each side of it). In the collider, I set this object as a trigger. I tag the center sprite as "goal" and the rim sprites as "rim" so that in my code, when the player is touching the goal, but NOT the rim (expressed as bools), it triggers the button UI to park the stand. I really wanted to add a feature where you HAVE to park well, and can't do a bad parking job to end the level -- it's a sense of realism and also a fun task to try and do.

* Pickup

&nbsp;	The supplyObject is the only pickup of this game. The sprite is a wooden box, which I made using Unity's sprite system. It has a collider, so that when collided with the player, it gets destroyed and adds 1 supply to the counter.

* UI - Compass

&nbsp;	The compass object is technically just a yellow triangle sprite that I rotate to face the direction that the goalObject is in relative to the player. I use public Transform variables, where I can drag and drop the player and goal objects so that I can create a Vector2 "line" between the goal's position and player's position. using the vector2's x and y values, you can use this function called Mathf.Atan2(x,y) to get the angle of the line in Radians, then convert it to degrees by multiplying it with Mathf.Rad2Deg, which is a constant number that I cannot remember. This yield the angle in degrees, and we can use Quaternion.Euler(0,0,angle-90) to rotate the arrow to the specified angle -- "-90" because by default, the arrow is facing upwards and we must calculate it from when it's facing right. Putting a colored circle sprite UI (on a different canvas for ordering) behind the arrow makes a useful compass UI!



* UI - SupplyCounter/end of level text

&nbsp;	These are text mesh pro textboxes that is updated to display how much supply you have. You do this by making a public reference to the textbox in your desired script, like one that has the variable you want to access like supply for example supplyText.text = $"supplies:{supplies}/7", then (if you have 6 supplies) it will display "Supplies: 6/7". The same logic goes for the end of level textbox that displays how much money you earned.



^I created prefabs of all these objects for use in every scene (level).



Future Development Plan (2-3 paragraphs):

How would you extend the game with additional levels?

What new game objects or mechanics would you add?

How would you expand the story or theme?



* I would extend the game by adding a stronger narrative storytelling in the level designs and goal. Like maybe you could be slowly moving your goal towards Area 54, where your alien family is being kept, and your goal is to infiltrate with the hot dog stand as a disguise of sorts. Also, if I ever have the resources to, I would like to add more complex patrol patterns and also obstacle types in additional levels for the player to have to navigate around. 

  Early on in my project, I had an idea for having an invisible radius around the player, so that after you park your stand, any people within the radius (by using collider triggers I think) would walk towards your stand (vector2 and rotating sprite, then transforming upwards) and "group up" so it really felt like they were "buying" your hotdogs. Maybe some money sounds, some money particle effects over time, and UI elements such as little pop-up text effects like "+$7" to really sell it.

Development Reflection (1-2 paragraphs):

What was the most challenging aspect of this project?

What did you learn about Unity or game development?

What would you do differently next time?



The most challenging aspect was getting started because the thing I had planned wasn't an "afternoon-scale" project but it was still large-scale compared to anything I had done before. What helped me get started was listing out all my tasks, albeit very general and broad, like make sprites for player, write movement code, etc. And that helped me to find starting points to get the project off the ground. I learned that a lot of planning goes into game development, and being able to strategize early on makes things go so much more smoothly than brute forcing it. This project took me a long time to complete, but at no point did I feel like I was beating a dead horse or experiencing coder's block, because I was operating on a "babysteps" model of progression. I definitely would get started earlier though, next time.


Extra Credit Work:



* I implemented my own custom sprites for all sprites of the hot dog stand, and every other object
* The compass UI was a complex application of UI that took it beyond the surface-level applications like text boxes
* Parking job being a factor in level completion is a unique gameplay mechanic I think
* I implemented sprite changes for the player based on game states.
* I implemented random color assignments for obstacles so that I didn't have to do them one-by-one, and randomness is always fun.
* I implemented audio for when you collide ("crash sounds") and when you complete the level ("cheering sound")
* I made all the "crash" audio clips myself using my voice on my iPhone, as I am an actor and have done voice acting gigs in the past before and I thought it would be fun and silly to do it myself. (Shameless plug) Check out my voice acting role on Netflix's Gundam: Requiem for Vengeance as a foreground character.
* Patrol systems are a complex game mechanic (but mine were simple in the grand scope of things)
* \*not sure if this counts\* For performance, I decided that I would use the same background map for each scene, but only use a small portion of it at a time, expanding the "play area" for each level, and destroying past-level objects to make space for new objects for the new levels, but I intentionally added code to make sure the GameManager didn't get destroyed on leading new scenes, so that I can track progress (total cash you get), in a script in the gamemanager object, for use at the display at the very end.
