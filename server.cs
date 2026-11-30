//########## Endless Zombies for Slayer

%error1 = forceRequiredAddon("Gamemode_Slayer");
if(%error1 == $Error::Addon_NotFound)
  error("ERROR: Gamemode_EndlessZombies - Required add-on Gamemode_Slayer not found!");

//### Gamemode
if(%error1 != $Error::Addon_NotFound){
	if(!$Slayer::Server::Dependencies::Gamemodes)
		exec("Add-ons/Gamemode_Slayer/Dependencies/Gamemodes.cs");
	Slayer.Gamemodes.addMode("Nazi Zombies","NZ",0,1);

	//### Preferences

	if(!$Slayer::Server::Dependencies::Preferences) exec("Add-ons/Gamemode_Slayer/Dependencies/Preferences.cs");


	Slayer.Prefs.addPref("NZ","Max Zombies Spawned","%mini.NZ_MaxZombies","int 0 100",20,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Base Health","%mini.NZ_BaseHealth","int 0 1000",50,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Health Increase","%mini.NZ_HealthInc","int 0 1000",25,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Starting Zombies Amount","%mini.NZ_StartAmount","int 0 25",4,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Amount Increase","%mini.NZ_AmountInc","int 0 50",2,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Hell Hounds Enabled","%mini.NZ_HellHounds","bool",false,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Hell-Hound Amount Per Player","%mini.NZ_HellHoundAmount","int 0 25",10,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Damage Points","%mini.NZ_DmgPoints","int 0 1000",10,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Kill Points","%mini.NZ_KillPoints","int 0 1000",50,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Kill Points (Headshot)","%mini.NZ_HeadshotKillPoints","int 0 1000",100,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Zombie Kill Points (Melee)","%mini.NZ_KillMeleePoints","int 0 1000",130,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Perk-a-colas Limit","%mini.NZ_PerksLimit","int 0 8",4,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Starting Points","%mini.NZ_StartingScore","int 0 999999",500,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Power-up Drop Chance","%mini.NZ_PowerupChance","int 0 100",2,0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Easter Egg Song","%mini.NZ_EasterEggSong","string 32","Stress",0,1,-1,"Rules NZ Mode");
	Slayer.Prefs.addPref("NZ","Gameover Music","%mini.NZ_GameoverMusic","string 32","Nacht Der Untoten",0,1,-1,"Rules NZ Mode");
	
	//Debug mode
	Slayer.Prefs.addPref("NZ","Debug Mode","%mini.NZ_DebugMode","bool",false,0,1,-1,"Rules NZ Mode");
	
	//Data blocks.
	exec("./Datablocks.cs");
	
	//Execute weapon datablocks included.
	exec("./Weapons/WunderwaffeDG2/DG2.cs");
	exec("./Weapons/Raygun/server.cs");
	exec("./Weapons/WinterHowl/WinterHowl.cs");
	
	exec("./Powerups/Powerups.cs");
	exec("./Emote_Revive.cs");
	exec("./ZombieAI.cs");
	exec("./AmmoSupport.cs");
	exec("./Package.cs");
	exec("./Minigame.cs");
}
