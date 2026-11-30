datablock fxDTSBrickData(NZ_ZombieSpawn)
{
  brickFile = "./4x4x1round.blb";
  category = "Nazi Zombies";
  subCategory = "Zombies";
  uiName = "Nazi Zombie Spawn";
  iconName = "";
};

datablock fxDTSBrickData(NZ_HellHoundSpawn)
{
  brickFile = "./4x4x1round.blb";
  category = "Nazi Zombies";
  subCategory = "Zombies";
  uiName = "Hell Hound Spawn";
  iconName = "";
};

//Variance of nodes.
datablock fxDTSBrickData(NZ_ZombieNode : brick2x2fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Node";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 1.2";
  offset="0 0 0";
};

datablock fxDTSBrickData(NZ_ZombieUpNode : brick2x2fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Up Node";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 0.6";
  offset="0 0 0.3";
};

datablock fxDTSBrickData(NZ_ZombieDownNode : brick2x2fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Down Node";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 0.6";
  offset="0 0 -0.3";
};

datablock fxDTSBrickData(NZ_ZombieDropNode : brick2x2fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Drop Node";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 3.6";
  offset="0 0 -1.8";
};


//1x1f (cuz you never know they need it)
datablock fxDTSBrickData(NZ_ZombieSmallNode : brick1x1fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Node Small";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 1.2";
  offset="0 0 0";
};

datablock fxDTSBrickData(NZ_ZombieUpSmallNode : brick1x1fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Up Node Small";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 0.6";
  offset="0 0 0.3";
};

datablock fxDTSBrickData(NZ_ZombieDownSmallNode : brick1x1fData)
{
  category = "Nazi Zombies";
  subCategory = "Nodes";
  uiName = "Nazi Zombie Down Node Small";
  iconName = "";
  isWaterBrick=true;
  isNZNode=true;
  SearchBox="4 4 0.6";
  offset="0 0 -0.3";
};


//Barricade and entry node.
datablock fxDTSBrickData(NZ_ZombieBarrier : brick1x4fData)
{
	category = "Nazi Zombies";
	subCategory = "Barricade";
	uiName = "Barricade Spawn";
	iconName = "";
};

//All the shops.
datablock fxDTSBrickData(NZ_ItemStore : brick1x2fData)
{
	category = "Nazi Zombies";
	subCategory = "Item";
	uiName = "Item Shop";
	iconName = "";
	isWaterBrick=true;
};

//Juggernog shop
datablock fxDTSBrickData(NZ_Juggernog : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Juggernog";
	jingle="musicData_Juggernog_Jingle";
};

//Double tap shop
datablock fxDTSBrickData(NZ_Doubletap : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Double Tap";
	jingle="musicData_Double_Tap_Jingle";
};

//Speed cola
datablock fxDTSBrickData(NZ_Speedcola : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Speed Cola";
	jingle="musicData_Speed_Cola_Jingle";
};

//Quick revive
datablock fxDTSBrickData(NZ_Quickrevive : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Quick Revive";
	jingle="musicData_Quick_Revive_Jingle";
};

//Mule Kick
datablock fxDTSBrickData(NZ_Mulekick : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Mule Kick";
	jingle="musicData_Mule_Kick_Jingle";
};

//Deadshot Daiquiri
datablock fxDTSBrickData(NZ_Deadshot : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Deadshot Daiquiri";
	jingle="musicData_Deadshot_Daiquiri_Jingle";
};

//PHD Flopper
datablock fxDTSBrickData(NZ_PHDFlopper : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="PHD Flopper";
	jingle="musicData_PHD_Flopper_Jingle";
};

//Stamin' Up
datablock fxDTSBrickData(NZ_StaminUp : NZ_ItemStore){
	subCategory = "Perk-a-colas";
	uiName="Stamin' Up";
	jingle="musicData_Stamin_Up_Jingle";
};

//Pack a punch
datablock fxDTSBrickData(NZ_PackAPunch : NZ_ItemStore){
	subCategory = "Pack-A-Punch";
	uiName="Pack-A-Punch";
	jingle="musicData_Pack_A_Punch";
};

//Door store
datablock fxDTSBrickData(NZ_DoorStore : NZ_ItemStore){
	subCategory = "Door";
	uiName="Door Store";
};

datablock fxDTSBrickData(NZ_BowieKnifeStore : NZ_ItemStore){
	uiName="Bowie Knife Store";
};

//Cushion brick, basically prevent fall-damage even without PHD.
datablock fxDTSBrickData(NZ_Cushion1x1f : brick1x1fData)
{
  category = "Nazi Zombies";
  subCategory = "Misc";
  uiName = "Cushion";
  iconName = "";
};


//Mystery box
datablock fxDTSBrickData(NZ_MysteryBoxLocation : brick2x6fData)
{
  category = "Nazi Zombies";
  subCategory = "Mystery Box";
  uiName = "Mystery Box Location";
  iconName = "";
  isMystery=true;
};

datablock fxDTSBrickData(NZ_MysteryBoxStart : brick2x6fData)
{
  category = "Nazi Zombies";
  subCategory = "Mystery Box";
  uiName = "Mystery Box Start Location";
  iconName = "";
  isMystery=true;
};

datablock fxDTSBrickData(NZ_TeddyBear){
	brickFile = "./2x2x2.blb";
	category = "Nazi Zombies";
	subCategory = "Easter Egg";
	uiName = "Teddy Bear";
	iconName = "Add-Ons/GM_NZ/2x2x2";
	isWaterBrick=true;
};

//Static object
datablock StaticShapeData(BarrierPlankShape)
{
  shapeFile = "./Plank.dts";
};

datablock StaticShapeData(MysteryBoxCloseShape)
{
  shapeFile = "./MysteryBoxClose.dts";
};

datablock StaticShapeData(MysteryBoxOpenShape)
{
  shapeFile = "./MysteryBoxOpen.dts";
};

datablock StaticShapeData(TeddyBearShape)
{
  shapeFile = "./TeddyBear.dts";
};

datablock TriggerData(AntiPlayerTrigger)
{
		tickPeriodMS = 100;
};

//Mystery box light
datablock fxLightData(NZ_BoxLight)
{
	uiName = "Mystery Box Light";

	LightOn = true;
	radius = 10;
	brightness = 6;
	color = "0.8 0.8 0 1";

	flareOn = false;
	flarebitmap = "";
	NearSize	= 2;
	FarSize = 1;
};

//Monkey bomb light
datablock fxLightData(NZ_MonkeyLight)
{
	uiName = "Monkey Bomb Light";

	LightOn = true;
	radius = 10;
	brightness = 6;
	color = "0.75 0.75 0.9 1";

	flareOn = false;
	flarebitmap = "";
	NearSize	= 2;
	FarSize = 1;
};

//Sounds
//Normal rounds
datablock AudioProfile(NZ_RoundStartSound)
{
  filename = "./RoundStart.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_RoundEndSound)
{
  filename = "./RoundEnd.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_BarricadeBuildSound)
{
  filename = "./BarrierRebuild.wav";
  description = AudioClose3d;
  preload = true;
};

//Weapon buy sound.
datablock AudioProfile(NZ_WeaponBuySound)
{
  filename = "./WeaponBuy.wav";
  description = AudioClose3d;
  preload = true;
};

//Perk Drink sound
datablock AudioProfile(NZ_DrinkPerk)
{
  filename = "./PerkBottles/DrinkPerk.wav";
  description = AudioClose3d;
  preload = true;
};

//Mystery
datablock AudioProfile(NZ_MysterySound)
{
  filename = "./MysteryMusic.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_SamanthaLaugh)
{
  filename = "./SamanthaLaughing.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ByeBye)
{
  filename = "./ByeBye.wav";
  description = AudioClose3d;
  preload = true;
};

//Hellhound rounds
datablock AudioProfile(NZ_HellHoundStartSound)
{
  filename = "./HellHoundStart.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HellHoundEndSound)
{
  filename = "./HellHoundEnd.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_FetchMeTheirSoulsSound)
{
  filename = "./FetchMeTheirSouls.wav";
  description = AudioClose3d;
  preload = true;
};

//Gameover musics
datablock AudioProfile(NZ_Gameover_NACHT_DER_UNTOTEN)
{
  filename = "./Gameovers/GameOverNacht.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_Gameover_VERRUCKT)
{
  filename = "./Gameovers/GameOverVerruckt.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_Gameover_SHI_NO_NUMA)
{
  filename = "./Gameovers/GameOverShiNoNuma.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_Gameover_DER_RIESE)
{
  filename = "./Gameovers/GameOverDerRiese.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_Gameover_ASCENSION)
{
  filename = "./Gameovers/GameOverAscension.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_Gameover_MOON)
{
  filename = "./Gameovers/GameOverMoon.wav";
  description = AudioClose3d;
  preload = true;
};

//The tedious part... (Mostly cuz of so many different variance)
//Ambient noise.
datablock AudioProfile(NZ_ZombieAmb0)
{
  filename = "./zombieSounds/ambient0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAmb1)
{
  filename = "./zombieSounds/ambient1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAmb2)
{
  filename = "./zombieSounds/ambient2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAmb3)
{
  filename = "./zombieSounds/ambient3.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAmb4)
{
  filename = "./zombieSounds/ambient4.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAmb5)
{
  filename = "./zombieSounds/ambient0.wav";
  description = AudioClose3d;
  preload = true;
};

//Attack noise
datablock AudioProfile(NZ_ZombieAtk0)
{
  filename = "./zombieSounds/attack0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk1)
{
  filename = "./zombieSounds/attack1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk2)
{
  filename = "./zombieSounds/attack2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk3)
{
  filename = "./zombieSounds/attack3.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk4)
{
  filename = "./zombieSounds/attack4.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk5)
{
  filename = "./zombieSounds/attack5.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk6)
{
  filename = "./zombieSounds/attack6.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk7)
{
  filename = "./zombieSounds/attack7.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk8)
{
  filename = "./zombieSounds/attack8.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk9)
{
  filename = "./zombieSounds/attack9.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk10)
{
  filename = "./zombieSounds/attack10.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk11)
{
  filename = "./zombieSounds/attack11.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk12)
{
  filename = "./zombieSounds/attack12.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk13)
{
  filename = "./zombieSounds/attack13.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk14)
{
  filename = "./zombieSounds/attack14.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieAtk15)
{
  filename = "./zombieSounds/attack15.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath0)
{
  filename = "./zombieSounds/death0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath1)
{
  filename = "./zombieSounds/death1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath2)
{
  filename = "./zombieSounds/death2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath3)
{
  filename = "./zombieSounds/death3.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath4)
{
  filename = "./zombieSounds/death4.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath5)
{
  filename = "./zombieSounds/death5.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath6)
{
  filename = "./zombieSounds/death6.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath7)
{
  filename = "./zombieSounds/death7.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath8)
{
  filename = "./zombieSounds/death8.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath9)
{
  filename = "./zombieSounds/death9.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_ZombieDeath10)
{
  filename = "./zombieSounds/death10.wav";
  description = AudioClose3d;
  preload = true;
};

//Zombie's player type
datablock PlayerData(PlayerNaziZombie : PlayerStandardArmor)
{
	minJetEnergy = 0;
	jetEnergyDrain = 0;
	canJet = 0;
	jumpForce = 0; //So they can't jump at all.

	uiName = "";
	showEnergyBar = false;
};


//Bitmaps

//Round sign
AddDamageType("Round1",   '<bitmap:Add-Ons/GM_NZ/r1>',    '<bitmap:Add-Ons/GM_NZ/r1>',0.5,1);
AddDamageType("Round2",   '<bitmap:Add-Ons/GM_NZ/r2>',    '<bitmap:Add-Ons/GM_NZ/r2>',0.5,1);
AddDamageType("Round3",   '<bitmap:Add-Ons/GM_NZ/r3>',    '<bitmap:Add-Ons/GM_NZ/r3>',0.5,1);
AddDamageType("Round4",   '<bitmap:Add-Ons/GM_NZ/r4>',    '<bitmap:Add-Ons/GM_NZ/r4>',0.5,1);
AddDamageType("Round5",   '<bitmap:Add-Ons/GM_NZ/r5>',    '<bitmap:Add-Ons/GM_NZ/r5>',0.5,1);
AddDamageType("Round6",   '<bitmap:Add-Ons/GM_NZ/r6>',    '<bitmap:Add-Ons/GM_NZ/r6>',0.5,1);
AddDamageType("Round7",   '<bitmap:Add-Ons/GM_NZ/r7>',    '<bitmap:Add-Ons/GM_NZ/r7>',0.5,1);
AddDamageType("Round8",   '<bitmap:Add-Ons/GM_NZ/r8>',    '<bitmap:Add-Ons/GM_NZ/r8>',0.5,1);
AddDamageType("Round9",   '<bitmap:Add-Ons/GM_NZ/r9>',    '<bitmap:Add-Ons/GM_NZ/r9>',0.5,1);
AddDamageType("Round10",   '<bitmap:Add-Ons/GM_NZ/r10>',    '<bitmap:Add-Ons/GM_NZ/r10>',0.5,1);

//Perks sign
AddDamageType("jg",   '<bitmap:Add-Ons/GM_NZ/jg>',    '<bitmap:Add-Ons/GM_NZ/jg>',0.5,1);
AddDamageType("dt",   '<bitmap:Add-Ons/GM_NZ/dt>',    '<bitmap:Add-Ons/GM_NZ/dt>',0.5,1);
AddDamageType("sc",   '<bitmap:Add-Ons/GM_NZ/sc>',    '<bitmap:Add-Ons/GM_NZ/sc>',0.5,1);
AddDamageType("qr",   '<bitmap:Add-Ons/GM_NZ/qr>',    '<bitmap:Add-Ons/GM_NZ/qr>',0.5,1);
AddDamageType("ds",   '<bitmap:Add-Ons/GM_NZ/ds>',    '<bitmap:Add-Ons/GM_NZ/ds>',0.5,1);
AddDamageType("phd",   '<bitmap:Add-Ons/GM_NZ/phd>',    '<bitmap:Add-Ons/GM_NZ/phd>',0.5,1);
AddDamageType("su",   '<bitmap:Add-Ons/GM_NZ/su>',    '<bitmap:Add-Ons/GM_NZ/su>',0.5,1);
AddDamageType("mk",   '<bitmap:Add-Ons/GM_NZ/mk>',    '<bitmap:Add-Ons/GM_NZ/mk>',0.5,1);

//Power ups
AddDamageType("d",   '<bitmap:Add-Ons/GM_NZ/d>',    '<bitmap:Add-Ons/GM_NZ/d>',0.5,1);
AddDamageType("i",   '<bitmap:Add-Ons/GM_NZ/i>',    '<bitmap:Add-Ons/GM_NZ/i>',0.5,1);
AddDamageType("f",   '<bitmap:Add-Ons/GM_NZ/f>',    '<bitmap:Add-Ons/GM_NZ/f>',0.5,1);

//Explosives HUD icons
AddDamageType("g",   '<bitmap:Add-Ons/GM_NZ/g>',    '<bitmap:Add-Ons/GM_NZ/g>',0.5,1);
AddDamageType("m",   '<bitmap:Add-Ons/GM_NZ/m>',    '<bitmap:Add-Ons/GM_NZ/m>',0.5,1);



//Zombie Arms Image
AddDamageType("YAARGH",   '',    '',0.75,1);
datablock ProjectileData(YAARGHProjectile)
{
   directDamage        = 50;
   directDamageType  = $DamageType::YAARGH;
   radiusDamageType  = $DamageType::YAARGH;
   //explosion           = swordExplosion;
   //particleEmitter     = as;

   muzzleVelocity      = 50;
   velInheritFactor    = 1;

   armingDelay         = 0;
   lifetime            = 100;
   fadeDelay           = 70;
   bounceElasticity    = 0;
   bounceFriction      = 0;
   isBallistic         = false;
   gravityMod = 0.0;

   hasLight    = false;
   lightRadius = 3.0;
   lightColor  = "0 0 0.5";

   uiName = "";
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(NZ_ZombieArmsImage)
{
   // Basic Item properties
   shapeFile = "base/data/shapes/empty.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 0;
   offset = "0 0 0";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = false;

   eyeOffset = "0.7 1.2 -0.25";

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = "";
   ammo = " ";
   projectile = YAARGHProjectile;
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = true;
   doRetraction = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "0.471 0.471 0.471 1.000";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 0.5;
	stateTransitionOnTimeout[0]      = "Ready";
	//stateSound[0]                    = swordDrawSound;

	stateName[1]                     = "Ready";
	stateTransitionOnTriggerDown[1]  = "PreFire";
	stateAllowImageChange[1]         = true;

	stateName[2]			= "PreFire";
	stateScript[2]                  = "onPreFire";
	stateAllowImageChange[2]        = false;
	stateTimeoutValue[2]            = 0.1;
	stateTransitionOnTimeout[2]     = "Fire";

	stateName[3]                    = "Fire";
	stateTransitionOnTimeout[3]     = "CheckFire";
	stateTimeoutValue[3]            = 0.2;
	stateFire[3]                    = true;
	stateAllowImageChange[3]        = false;
	stateSequence[3]                = "Fire";
	stateScript[3]                  = "onFire";
	stateWaitForTimeout[3]		= true;

	stateName[4]			= "CheckFire";
	stateTransitionOnTriggerUp[4]	= "StopFire";
	stateTransitionOnTriggerDown[4]	= "Fire";

	
	stateName[5]                    = "StopFire";
	stateTransitionOnTimeout[5]     = "Ready";
	stateTimeoutValue[5]            = 0.2;
	stateAllowImageChange[5]        = false;
	stateWaitForTimeout[5]		= true;
	stateSequence[5]                = "StopFire";
	stateScript[5]                  = "onStopFire";


};

function NZ_ZombieArmsImage::onMount(%this,%obj,%slot){
	%obj.playthread(1,armReadyBoth);
}

function NZ_ZombieArmsImage::onPreFire(%this, %obj, %slot)
{
	%obj.playthread(2, activate2);
}

function NZ_ZombieArmsImage::onStopFire(%this, %obj, %slot)
{	
	%obj.playthread(1, armReadyBoth);
}


//Hell hound's bite
AddDamageType("BITE",   '',    '',0.75,1);
datablock ProjectileData(BITEProjectile)
{
   directDamage        = 33.75;
   directDamageType  = $DamageType::BITE;
   radiusDamageType  = $DamageType::BITE;
   //explosion           = swordExplosion;
   //particleEmitter     = as;

   muzzleVelocity      = 50;
   velInheritFactor    = 1;

   armingDelay         = 0;
   lifetime            = 100;
   fadeDelay           = 70;
   bounceElasticity    = 0;
   bounceFriction      = 0;
   isBallistic         = false;
   gravityMod = 0.0;

   hasLight    = false;
   lightRadius = 3.0;
   lightColor  = "0 0 0.5";

   uiName = "";
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(NZ_HHBiteImage)
{
   // Basic Item properties
   shapeFile = "base/data/shapes/empty.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 0;
   offset = "0 0 0";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = false;

   eyeOffset = "0.7 1.2 -0.25";

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = "";
   ammo = " ";
   projectile = BITEProjectile;
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = true;
   doRetraction = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "0.471 0.471 0.471 1.000";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 0.5;
	stateTransitionOnTimeout[0]      = "Ready";
	//stateSound[0]                    = swordDrawSound;

	stateName[1]                     = "Ready";
	stateTransitionOnTriggerDown[1]  = "PreFire";
	stateAllowImageChange[1]         = true;

	stateName[2]			= "PreFire";
	stateScript[2]                  = "onPreFire";
	stateAllowImageChange[2]        = false;
	stateTimeoutValue[2]            = 0.1;
	stateTransitionOnTimeout[2]     = "Fire";

	stateName[3]                    = "Fire";
	stateTransitionOnTimeout[3]     = "CheckFire";
	stateTimeoutValue[3]            = 0.2;
	stateFire[3]                    = true;
	stateAllowImageChange[3]        = false;
	stateSequence[3]                = "Fire";
	stateScript[3]                  = "onFire";
	stateWaitForTimeout[3]		= true;

	stateName[4]			= "CheckFire";
	stateTransitionOnTriggerUp[4]	= "StopFire";
	stateTransitionOnTriggerDown[4]	= "Fire";

	
	stateName[5]                    = "StopFire";
	stateTransitionOnTimeout[5]     = "Ready";
	stateTimeoutValue[5]            = 0.2;
	stateAllowImageChange[5]        = false;
	stateWaitForTimeout[5]		= true;
	stateSequence[5]                = "StopFire";
	stateScript[5]                  = "onStopFire";


};


//Playertype for the survivors
datablock PlayerData(NZ_PlayerArmor : PlayerStandardArmor)
{
	maxDamage=100;
	canJet=false;
	uiName = "Nazi Zombies";
	showEnergyBar = false;
	minImpactSpeed=13; //This is equivelant to triggering at 8 stud height roughly.
	
	speedDamageScale=5.769231; //100HP for double the height at 16 stud (75HP when triggered)
	
	jumpForce=710;
	isNZDatablock=true;
	
	crouchBoundingBox = PlayerStandardArmor.boundingBox; //Same collision box when crouching, no point in crouching.
	
	maxTools = 2;
	maxWeapons = 2;
};

datablock PlayerData(NZ_PlayerJugArmor : NZ_PlayerArmor)
{
	maxDamage=250;
	canJet=false;
	uiName = "Nazi Zombies Juggernaut";
};

datablock PlayerData(NZ_PlayerStaminArmor : NZ_PlayerArmor)
{
	maxForwardSpeed = 7.7;
    maxBackwardSpeed = 4.4;
    maxSideSpeed = 6.6;

    maxForwardCrouchSpeed = 3.3;
    maxBackwardCrouchSpeed = 2.2;
    maxSideCrouchSpeed = 2.2;

    maxUnderwaterForwardSpeed = 9.24;
    maxUnderwaterBackwardSpeed = 8.58;
    maxUnderwaterSideSpeed = 8.58;
	
	uiName = "Nazi Zombies Stamin' Up";
};

datablock PlayerData(NZ_PlayerMuleArmor : NZ_PlayerArmor)
{
	uiName = "Nazi Zombies Mule Kick";
	maxTools = 3;
	maxWeapons = 3;
};

//Stamin' Up and Mule kick!
datablock PlayerData(NZ_PlayerStaminMuleArmor : NZ_PlayerStaminArmor){
	maxTools = 3;
	maxWeapons = 3;
	uiName="";
};

//Mule Kick and Jug!
datablock PlayerData(NZ_PlayerJugMuleArmor : NZ_PlayerJugArmor){
	maxTools = 3;
	maxWeapons = 3;
	uiName="";
};

//Stamin' Up and Juggernog together!
datablock PlayerData(NZ_PlayerStaminJugArmor : NZ_PlayerStaminArmor){
	maxDamage=250;
	uiName="";
};

//Mule Kick, Jug and Stamin' Up!
datablock PlayerData(NZ_PlayerStaminJugMuleArmor : NZ_PlayerStaminArmor){
	maxDamage=250;
	maxTools = 3;
	maxWeapons = 3;
	uiName="";
};

datablock PlayerData(NZ_PlayerReviveArmor : NZ_PlayerArmor)
{
	//Make them can't move at all.
	sequence1 = NZ_PlayerArmor.sequence34;
	sequence2 = NZ_PlayerArmor.sequence34;
	
	maxForwardSpeed = NZ_PlayerArmor.maxForwardSpeed * 0.2;
    maxBackwardSpeed = NZ_PlayerArmor.maxForwardSpeed * 0.2;
    maxSideSpeed = NZ_PlayerArmor.maxSideSpeed * 0.2;

    maxForwardCrouchSpeed = 0;
    maxBackwardCrouchSpeed = 0;
    maxSideCrouchSpeed = 0;

    maxUnderwaterForwardSpeed = 0;
    maxUnderwaterBackwardSpeed = 0;
    maxUnderwaterSideSpeed = 0;
	
	jumpForce = 0; //Make them can't jump either.
	
	maxDamage=99;
	canJet=false;
	uiName = "";
	showEnergyBar = false;
};


//Knife shit.
//Zombie Arms Image
AddDamageType("NZKnife",   '%1 suicided',    '%1 stabbed %2',0.75,1);
datablock ProjectileData(NZKnifeProjectile)
{
   directDamage        = 100;
   directDamageType  = $DamageType::NZKnife;
   radiusDamageType  = $DamageType::NZKnife;
   //explosion           = swordExplosion;
   //particleEmitter     = as;

   muzzleVelocity      = 50;
   velInheritFactor    = 1;

   armingDelay         = 0;
   lifetime            = 100;
   fadeDelay           = 70;
   bounceElasticity    = 0;
   bounceFriction      = 0;
   isBallistic         = false;
   gravityMod = 0.0;

   hasLight    = false;
   lightRadius = 3.0;
   lightColor  = "0 0 0.5";

   uiName = "";
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(NZKnifeImage)
{
   // Basic Item properties
   shapeFile = "./NZKnife.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 1;
   offset = "0 0 0";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = false;

   eyeOffset = "0.7 1.2 -0.25";

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = "";
   ammo = " ";
   projectile = NZKnifeProjectile;
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = true;
   doRetraction = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "0.471 0.471 0.471 1.000";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 0.0;
	stateTransitionOnTimeout[0]      = "Fire";
	//stateSound[0]                    = swordDrawSound;

	stateName[1]                    = "Fire";
	stateTransitionOnTimeout[1]     = "FinishStab";
	stateTimeoutValue[1]            = 0.15;
	stateFire[1]                    = true;
	stateAllowImageChange[1]        = false;
	stateSequence[1]                = "Fire";
	stateScript[1]                  = "onFire";
	stateWaitForTimeout[1]		= true;

	stateName[2]			= "FinishStab";
	stateTimeoutValue[2]    = 0.35;
	stateTransitionOntimeout[2] = "Finish";
	
	stateName[3]					= "Finish";
	stateScript[3]					= "OnFinish";


};

function NZKnifeImage::OnFinish(%this,%obj,%slot)
{
	%obj.unmountImage(%slot);
}

function NZKnifeImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);

	%obj.hideNode("LHand");
	%obj.hideNode("LHook");

	%obj.playthread(1, armReadyLeft);

}

function NZKnifeImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);

	%obj.playthread(1, root);

	%obj.unHideNode("ALL");

	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}

	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}


//Another knife except it is BOWIE KNIFE >:)
datablock ProjectileData(NZBowieKnifeProjectile)
{
   directDamage        = 500;
   directDamageType  = $DamageType::NZKnife;
   radiusDamageType  = $DamageType::NZKnife;
   //explosion           = swordExplosion;
   //particleEmitter     = as;

   muzzleVelocity      = 50;
   velInheritFactor    = 1;

   armingDelay         = 0;
   lifetime            = 100;
   fadeDelay           = 70;
   bounceElasticity    = 0;
   bounceFriction      = 0;
   isBallistic         = false;
   gravityMod = 0.0;

   hasLight    = false;
   lightRadius = 3.0;
   lightColor  = "0 0 0.5";

   uiName = "";
};

datablock ItemData(NZBowieKnifeItem)
{
	category = "Weapon";  // Mission editor category
	className = "Weapon"; // For inventory system

	 // Basic Item Properties
	shapeFile = "./BowieKnifeItem.dts";
	rotate = false;
	mass = 1;
	density = 0.2;
	elasticity = 0.2;
	friction = 0.6;
	emap = true;

	//gui stuff
	uiName = "Bowie Knife";
	iconName = "./icon_bowie";
	doColorShift = true;
	colorShiftColor = "1 1 1 1.000";

	 // Dynamic properties defined by the scripts
	image = NZBowieKnifeImage;
	canDrop = true;
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(NZBowieKnifeImage)
{
   // Basic Item properties
   shapeFile = "./BowieKnife.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 1;
   offset = "0 0 0";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = false;

   eyeOffset = "0.7 1.2 -0.25";

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = "";
   ammo = " ";
   projectile = NZBowieKnifeProjectile;
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = true;
   doRetraction = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "0.471 0.471 0.471 1.000";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 0.0;
	stateTransitionOnTimeout[0]      = "Fire";
	//stateSound[0]                    = swordDrawSound;

	stateName[1]                    = "Fire";
	stateTransitionOnTimeout[1]     = "FinishStab";
	stateTimeoutValue[1]            = 0.15;
	stateFire[1]                    = true;
	stateAllowImageChange[1]        = false;
	stateSequence[1]                = "Fire";
	stateScript[1]                  = "onFire";
	stateWaitForTimeout[1]		= true;

	stateName[2]			= "FinishStab";
	stateTimeoutValue[2]    = 0.35;
	stateTransitionOntimeout[2] = "Finish";
	
	stateName[3]					= "Finish";
	stateScript[3]					= "OnFinish";


};

function NZBowieKnifeImage::OnFinish(%this,%obj,%slot)
{
	%obj.unmountImage(%slot);
}

function NZBowieKnifeImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);

	%obj.hideNode("LHand");
	%obj.hideNode("LHook");

	%obj.playthread(1, armReadyLeft);

}

function NZBowieKnifeImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);

	%obj.playthread(1, root);

	%obj.unHideNode("ALL");

	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}

	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

//This is important just so I can bypass badspot stupid fucking damage limit
//because of mclampf(%dmg,-100,100); like what the reason for it Eric?!
function NZBowieKnifeProjectile::damage(%this,%obj,%col,%fade,%pos,%normal)
{
   if(%this.directDamage <= 0)
      return;

   %damageType = $DamageType::Direct;
   if(%this.DirectDamageType)
      %damageType = %this.DirectDamageType;

   %scale = getWord(%obj.getScale(), 2);
   %directDamage = %this.directDamage * %scale;

   if(%col.getType() & $TypeMasks::PlayerObjectType)
   {
      %col.damage(%obj, %pos, %directDamage, %damageType);
   }
   else
   {
      %col.damage(%obj, %pos, %directDamage, %damageType);
   }	
}

//Playertype package

function Player::NZ_Regenerating(%this){
	
	if(%this.getDamageLevel() > 0 && %this.getDatablock() != NZ_PlayerReviveArmor.getId()){
		%this.addHealth(50);
		%delay=3000;
		if(%this.client.hasQR){
			%delay=1500; //Make them be able to regenerate 2x faster.
		}
		%this.regenerating=%this.schedule(%delay,"NZ_Regenerating");
	}
}

function Player::NZ_Revive(%this){
	//Mark them as no longer down, and back for battle :3
	%this.client.Downed=false;
	%this.client.Reviving=false;
	%this.playThread(0,root);
	%this.changeDatablock(NZ_PlayerArmor);
}

function Player::NZ_RemovePerks(%this){
	%this.client.hasQR=false;
	%this.client.hasSC=false;
	%this.client.hasDT=false;
	%this.client.hasJG=false;
	%this.client.hasPHD=false;
	%this.client.hasDS=false;
	%this.client.hasSU=false;
	%this.client.hasMK=false;
	%this.client.PerksHUD="";
	%this.client.PerksCount=0;
}

function Player::NZ_ReviveLoop(%this){
	
	if(!%this.client.Reviving){
		%this.addHealth(-1.65); //Slowly make them bleed out.
	
		//Make them emote revive sign, depend on their damage level.
		%dmg=%this.getDamageLevel();
		if(%dmg <= 33){
			%proj=ReviveProjectile;
			%this.setDamageFlash(0.25);
		}else if(%dmg <= 66){
			%proj=ReviveOrangeProjectile;
			%this.setDamageFlash(0.5);
		}else if(%dmg <= 99){
			%proj=ReviveRedProjectile;
			%this.setDamageFlash(1);
		}
	}else{
		%proj=ReviveWhiteProjectile;
	}
	
	//We are going to create the projectile, cuz i think the emote function
	//have like a anti-spam shit...
	%p=new Projectile(){
		datablock=%proj;
		initialVelocity="0 0 0";
		initialPosition=vectorAdd(%this.getEyePoint(),"0 0 0.6");
	};
	MissionCleanup.add(%p);
	%p.explode();
	
	if(%this.client.Downed && %this.getState() !$= "Dead"){
		%this.reviveSchedule=%this.schedule(500,"NZ_ReviveLoop");
	}else{
		//End sitting thread.
		cancel(%this.reviveSchedule);
	}
}



//Hell hound datablocks

//Spawn emitters

//Actual playertype

//CREDIT FOR THE MODEL GOES TO CONAN. PLEASE GIVE HIM CREDIT FOR THE MODEL, NOT ME OKAY?

datablock TSShapeConstructor(ShepherdDogDts)
{
	baseShape  = "./HellHound/dog.dts";
	sequence0  = "./HellHound/dog_root.dsq root";

	sequence1  = "./HellHound/dog_run.dsq run";
	sequence2  = "./HellHound/dog_walk.dsq walk";
	sequence3  = "./HellHound/dog_back.dsq back";
	sequence4  = "./HellHound/dog_side.dsq side";

	sequence5  = "./HellHound/dog_crouch.dsq crouch";
	sequence6  = "./HellHound/dog_crouchwalk.dsq crouchRun";
	sequence7  = "./HellHound/dog_crouchback.dsq crouchBack";
	sequence8  = "./HellHound/dog_crouchside.dsq crouchSide";

	sequence9  = "./HellHound/dog_look.dsq look";
	sequence10 = "./HellHound/dog_headside.dsq headside";
	sequence11 = "./HellHound/dog_root.dsq headUp";

	sequence12 = "./HellHound/dog_jump.dsq jump";
	sequence13 = "./HellHound/dog_standjump.dsq standjump";
	sequence14 = "./HellHound/dog_root.dsq fall";
	sequence15 = "./HellHound/dog_root.dsq land";

	sequence16 = "./HellHound/dog_activateLoop.dsq armAttack";
	sequence17 = "./HellHound/dog_root.dsq armReadyLeft";
	sequence18 = "./HellHound/dog_root.dsq armReadyRight";
	sequence19 = "./HellHound/dog_root.dsq armReadyBoth";
	sequence20 = "./HellHound/dog_root.dsq spearready";  
	sequence21 = "./HellHound/dog_root.dsq spearThrow";

	sequence22 = "./HellHound/dog_side.dsq talk";  

	sequence23 = "./HellHound/dog_death.dsq death1"; 
	
	sequence24 = "./HellHound/dog_root.dsq shiftUp";
	sequence25 = "./HellHound/dog_root.dsq shiftDown";
	sequence26 = "./HellHound/dog_root.dsq shiftAway";
	sequence27 = "./HellHound/dog_root.dsq shiftTo";
	sequence28 = "./HellHound/dog_root.dsq shiftLeft";
	sequence29 = "./HellHound/dog_root.dsq shiftRight";
	sequence30 = "./HellHound/dog_root.dsq rotCW";
	sequence31 = "./HellHound/dog_root.dsq rotCCW";

	sequence32 = "./HellHound/dog_root.dsq undo";
	sequence33 = "./HellHound/dog_root.dsq plant";

	sequence34 = "./HellHound/dog_sit.dsq sit";

	sequence35 = "./HellHound/dog_root.dsq wrench";

   sequence36 = "./HellHound/dog_activate.dsq activate";
   sequence37 = "./HellHound/dog_activate.dsq activate2";

   sequence38 = "./HellHound/dog_root.dsq leftrecoil";
};

datablock PlayerData(PlayerHellHound : PlayerStandardArmor)
{
	shapeFile = "./HellHound/dog.dts";
	minJetEnergy = 0;
	jetEnergyDrain = 0;
	canJet = 0;
	
	maxForwardSpeed = 8.4;
    maxBackwardSpeed = 4.8;
    maxSideSpeed = 7.2;

    maxForwardCrouchSpeed = 3.6;
    maxBackwardCrouchSpeed = 2.4;
    maxSideCrouchSpeed = 2.4;

    maxUnderwaterForwardSpeed = 10.08;
    maxUnderwaterBackwardSpeed = 9.36;
    maxUnderwaterSideSpeed = 9.36;
	
	boundingBox			= vectorScale("1.6 1.6 2.2", 4);
	crouchBoundingBox	= vectorScale("1.6 1.6 1.43", 4);

	uiName = "";
	showEnergyBar = false;
};



//Hell hound sounds.

//Ambient
datablock AudioProfile(NZ_HHAmb0)
{
  filename = "./HellHound/HHAmb0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb1)
{
  filename = "./HellHound/HHAmb1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb2)
{
  filename = "./HellHound/HHAmb2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb3)
{
  filename = "./HellHound/HHAmb3.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb4)
{
  filename = "./HellHound/HHAmb4.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb5)
{
  filename = "./HellHound/HHAmb5.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb6)
{
  filename = "./HellHound/HHAmb6.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb7)
{
  filename = "./HellHound/HHAmb7.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb8)
{
  filename = "./HellHound/HHAmb8.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb9)
{
  filename = "./HellHound/HHAmb9.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb10)
{
  filename = "./HellHound/HHAmb10.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAmb11)
{
  filename = "./HellHound/HHAmb11.wav";
  description = AudioClose3d;
  preload = true;
};


//Close

datablock AudioProfile(NZ_HHClose0)
{
  filename = "./HellHound/HHClose0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHClose1)
{
  filename = "./HellHound/HHClose1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHClose2)
{
  filename = "./HellHound/HHClose2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHClose3)
{
  filename = "./HellHound/HHClose3.wav";
  description = AudioClose3d;
  preload = true;
};


//Attack

datablock AudioProfile(NZ_HHAtk0)
{
  filename = "./HellHound/HHAtk0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAtk1)
{
  filename = "./HellHound/HHAtk1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAtk2)
{
  filename = "./HellHound/HHAtk2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAtk3)
{
  filename = "./HellHound/HHAtk3.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAtk4)
{
  filename = "./HellHound/HHAtk4.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAtk5)
{
  filename = "./HellHound/HHAtk5.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHAtk6)
{
  filename = "./HellHound/HHAtk6.wav";
  description = AudioClose3d;
  preload = true;
};


//Death

datablock AudioProfile(NZ_HHDeath0)
{
  filename = "./HellHound/HHDeath0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHDeath1)
{
  filename = "./HellHound/HHDeath1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHDeath2)
{
  filename = "./HellHound/HHDeath2.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHDeath3)
{
  filename = "./HellHound/HHDeath3.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHDeath4)
{
  filename = "./HellHound/HHDeath4.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHDeath5)
{
  filename = "./HellHound/HHDeath5.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHDeath6)
{
  filename = "./HellHound/HHDeath6.wav";
  description = AudioClose3d;
  preload = true;
};


//Spawn shit

datablock AudioProfile(NZ_HHSpawn0)
{
  filename = "./HellHound/HHSpawn0.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHSpawn1)
{
  filename = "./HellHound/HHSpawn1.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_HHStrike)
{
  filename = "./HellHound/HHStrike.wav";
  description = AudioClose3d;
  preload = true;
};

//Emitters for the hell hound.

//Spawning explosion.
datablock ParticleData(HHSpawnParticle)
{
	dragCoefficient = 1;
	gravityCoefficient = -1.5;
	inheritedVelFactor = 0;
	constantAcceleration = 0;
	lifetimeMS = 1000;
	lifetimeVarianceMS = 0;
	textureName = "./bolt";
	spinSpeed = 0;
	spinRandomMin = 0;
	spinRandomMax = 0;
	colors[0] = "0.5 0.71 0.75 1";
	colors[1] = "0.8 0.91 0.95 1";
	colors[2] = "0.5 0.71 0.75 1";
	colors[3] = "0.2 0.31 0.35 1";
	sizes[0] = 0;
	sizes[1] = 2;
	sizes[2] = 0.75;
	sizes[3] = 0.1;
	times[0] = 0;
	times[1] = 0.1;
	times[2] = 0.2;
	times[3] = 1;
	useInvAlpha = false;
};

datablock ParticleEmitterData(HHSpawnEmitter)
{
	uiName = "";
	ejectionPeriodMS = 20;
	periodVarianceMS = 0;
	ejectionVelocity = 0;
	ejectionOffset = 0.66;
	thetaMin = 0;
	thetaMax = 180;
	phiReferenceVel = 0;
	phiVariance = 360;
	overrideAdvance = false;
	useEmitterColors = false;
	particles = HHSpawnParticle;
};



//PHD projectile
if(!isObject(rocketExplosion)){
	datablock AudioProfile(rocketExplodeSound){
		filename    = "./tntExplode.wav";
		description = AudioDefault3d;
		preload = true;
	};
}

datablock ParticleData(PHDExplosionParticle)
{
   dragCoefficient      = 8;
   gravityCoefficient   = -5;
   inheritedVelFactor   = 0.2;
   constantAcceleration = 0.0;
   lifetimeMS           = 700;
   lifetimeVarianceMS   = 300;
   textureName          = "base/data/particles/cloud";
   spinSpeed		= 10.0;
   spinRandomMin		= -50.0;
   spinRandomMax		= 50.0;
   colors[0]     = "0.9 0.5 0.0 0.9";
   colors[1]     = "0.0 0.0 0.0 0.9";
   colors[2]     = "0.0 0.0 0.0 0.0";

   sizes[0]      = 8.0;
   sizes[1]      = 15.0;
   sizes[2]      = 12.0;

   times[0] = 0.0;
   times[1] = 0.4;
   times[2] = 1.0;

   useInvAlpha = true;
};
datablock ParticleEmitterData(PHDExplosionEmitter)
{
   ejectionPeriodMS = 3;
   periodVarianceMS = 0;
   ejectionVelocity = 15;
   velocityVariance = 1.0;
   ejectionOffset   = 3.0;
   thetaMin         = 89;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "PHDExplosionParticle";
};

datablock ParticleData(PHDExplosionRingParticle)
{
   dragCoefficient      = 8;
   gravityCoefficient   = -0.5;
   inheritedVelFactor   = 0.2;
   constantAcceleration = 0.0;
   lifetimeMS           = 40;
   lifetimeVarianceMS   = 10;
   textureName          = "base/data/particles/star1";
   spinSpeed		= 10.0;
   spinRandomMin		= -500.0;
   spinRandomMax		= 500.0;
   colors[0]     = "1 0.5 0.0 0.5";
   colors[1]     = "0.9 0.0 0.0 0.0";
   sizes[0]      = 8;
   sizes[1]      = 13;

   useInvAlpha = false;
};
datablock ParticleEmitterData(PHDExplosionRingEmitter)
{
   lifeTimeMS = 50;

   ejectionPeriodMS = 1;
   periodVarianceMS = 0;
   ejectionVelocity = 5;
   velocityVariance = 0.0;
   ejectionOffset   = 3.0;
   thetaMin         = 0;
   thetaMax         = 180;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "PHDExplosionRingParticle";
};


datablock ParticleData(PHDExplosionChunkParticle)
{
   dragCoefficient      = 0;
   gravityCoefficient   = 3;
   inheritedVelFactor   = 0.2;
   constantAcceleration = 0.0;
   lifetimeMS           = 1400;
   lifetimeVarianceMS   = 1300;
   textureName          = "base/data/particles/chunk";
   spinSpeed		= 10.0;
   spinRandomMin		= -500.0;
   spinRandomMax		= 500.0;
   colors[0]     = "0.1 0.1 0.1 0.5";
   colors[1]     = "0.0 0.0 0.0 0.5";
   sizes[0]      = 0.7;
   sizes[1]      = 0;

   useInvAlpha = true;
};
datablock ParticleEmitterData(PHDExplosionChunkEmitter)
{
   lifeTimeMS = 25;

   ejectionPeriodMS = 1;
   periodVarianceMS = 0;
   ejectionVelocity = 25;
   velocityVariance = 0.0;
   ejectionOffset   = 3.0;
   thetaMin         = 0;
   thetaMax         = 180;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "PHDExplosionChunkParticle";
};


datablock ExplosionData(PHDExplosion)
{
   explosionShape = "";
   soundProfile = rocketExplodeSound;

   lifeTimeMS = 150;

   particleEmitter = PHDExplosionEmitter;
   particleDensity = 10;
   particleRadius = 0.2;

   emitter[0] = PHDExplosionRingEmitter;
   emitter[1] = PHDExplosionChunkEmitter;

   faceViewer     = true;
   explosionScale = "1 1 1";

   shakeCamera = true;
   camShakeFreq = "10.0 11.0 10.0";
   camShakeAmp = "3.0 10.0 3.0";
   camShakeDuration = 0.5;
   camShakeRadius = 20.0;

   // Dynamic light
   lightStartRadius = 5;
   lightEndRadius = 20;
   lightStartColor = "1 1 0 1";
   lightEndColor = "1 0 0 0";

   damageRadius = 6;
   radiusDamage = 500;

   impulseRadius = 0;
   impulseForce = 0;
};

if(!$DamageType::RocketDirect)
   AddDamageType("RocketDirect",   '<bitmap:add-ons/Projectile_GravityRocket/rocket> %1',    '%2 <bitmap:add-ons/Projectile_GravityRocket/rocket> %1',1,1);
if(!$DamageType::RocketRadius)
   AddDamageType("RocketRadius",   '<bitmap:add-ons/Projectile_GravityRocket/rocketRadius> %1',    '%2 <bitmap:add-ons/Projectile_GravityRocket/rocketRadius> %1',1,0);
datablock ProjectileData(PHDProjectile)
{
   projectileShapeName = "base/data/shapes/empty.dts";
   directDamage        = 0;
   directDamageType = $DamageType::RocketDirect;
   radiusDamageType = $DamageType::RocketRadius;
   impactImpulse	   = 0;
   verticalImpulse	   = 0;
   explosion           = PHDExplosion;
   //particleEmitter     = "";

   brickExplosionRadius = 0;
   brickExplosionImpact = false;          //destroy a brick if we hit it directly?
   brickExplosionForce  = 0;             
   brickExplosionMaxVolume = 0;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 0;  //max volume of bricks that we can destroy if they aren't connected to the ground (should always be >= brickExplosionMaxVolume)

   //sound = rocketLoopSound;

   muzzleVelocity      = 65;
   velInheritFactor    = 1.0;

   armingDelay         = 00;
   lifetime            = 1000;
   fadeDelay           = 1000;
   bounceElasticity    = 0;
   bounceFriction      = 0;
   isBallistic         = false;
   gravityMod = 0;

   hasLight    = true;
   lightRadius = 5.0;
   lightColor  = "1 0.5 0.0";

   uiName = ""; //naming it this way so it's next to the rocket in the alphabetized list
};

//Perk-a-cola bottles

//Juggernog
datablock ShapeBaseImageData(PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/JGBottle.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 0;
   offset = "0 0 0";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off. 
   correctMuzzleVector = false;

   eyeOffset = "0 0 0";

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = "";
   ammo = " ";
   projectile = ''; //We don't need a fucking projectile...
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = true;
   doRetraction = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "1.0 0.0 0.0 1.0";
   
   isPerkBottle=true;

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	//stateSound[0]					 = NZ_DrinkPerk;
	stateTimeoutValue[0]             = 0.25;
	stateTransitionOnTimeout[0]      = "PreDrink";
	stateSequence[0]				 = "CapOff";
	stateAllowImageChange[0]		 = false;
	//stateSound[0]                    = swordDrawSound;

	stateName[1]                    = "PreDrink";
	stateTransitionOnTimeout[1]     = "Drink";
	stateTimeoutValue[1]            = 0.25;
	//stateFire[1]                    = true;
	stateAllowImageChange[1]        = false;
	stateSequence[1]                = "PreDrink";
	stateWaitForTimeout[1]		= true;

	stateName[2]                    = "Drink";
	stateTransitionOnTimeout[2]     = "Throw";
	stateTimeoutValue[2]            = 1.0;
	//stateFire[2]                    = true;
	stateAllowImageChange[2]        = false;
	stateWaitForTimeout[2]		= true;
	
	stateName[3]                    = "Throw";
	//stateSound[3]					= NZ_BurpAndShatter;
	stateTransitionOnTimeout[3]     = "Drank";
	stateTimeoutValue[3]            = 0.1;
	//stateFire[3]                    = true;
	stateAllowImageChange[3]        = false;
	stateSequence[3]                = "Throw";
	stateScript[3]					= "onThrow";
	stateWaitForTimeout[3]		= true;
	
	stateName[4]					= "Drank";
	stateScript[4]					= "onDrank";
};

function PerkBottleJGImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);

	%obj.hideNode("RHand");
	%obj.hideNode("RHook");

	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);

}

function PerkBottleJGImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);

	%obj.playthread(1, root);

	%obj.unHideNode("ALL");

	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}

	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleJGImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/jg>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=2500;
	
	%cl.hasJG=true;
	//Update their playertype to jug.
	%obj.changeDatablock(NZ_PlayerJugArmor);
	
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Double Tap
datablock ShapeBaseImageData(PerkBottleDTImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/DTBottle.dts";

   colorShiftColor = "1.0 0.5 0.0 1.0";
};

function PerkBottleDTImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottleDTImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleDTImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/dt>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=2000;
	
	%cl.hasDT=true;
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Speed Cola
datablock ShapeBaseImageData(PerkBottleSCImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/SCBottle.dts";

   colorShiftColor = "0.0 1.0 0.0 1.0";
};

function PerkBottleSCImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottleSCImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleSCImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/sc>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=3000;
	
	%cl.hasSC=true;
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Quick revive
datablock ShapeBaseImageData(PerkBottleQRImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/QRBottle.dts";

   colorShiftColor = "0.0 1.0 1.0 1.0";
};

function PerkBottleQRImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottleQRImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleQRImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/qr>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk){
		%cl.NZ_FreePerk=false; //Set it back to false.
	}else{
		%mini=getMinigameFromObject(%obj);
		if(%mini.numMembers == 1){
			%cl.score-=500;
			%mini.NZ_SoloQR--;
		}else{
			%cl.score-=1500;
		}
	}
	
	%cl.hasQR=true;
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Mule-kick
datablock ShapeBaseImageData(PerkBottleMKImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/MKBottle.dts";

   colorShiftColor = "0.667 0.0 0.0 1.0";
};

function PerkBottleMKImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottleMKImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleMKImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/mk>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=4000;
	
	%cl.hasMK=true;
	//Update their playertype to mule.
	%obj.changeDatablock(NZ_PlayerMuleArmor);
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Deadshot-Daiquiri
datablock ShapeBaseImageData(PerkBottleDSImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/DSBottle.dts";

   colorShiftColor = "0.25 0.25 0.25 1.0";
};

function PerkBottleDSImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottleDSImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleDSImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/ds>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=1500;
	
	%cl.hasDS=true;
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Old abandoned function when trying to do aimbot effect of deadshot daiquiri
function NZ_DeadshotAim(%obj){
	
	if(isObject(%mini=getMinigameFromObject(%obj)) && %mini.isNZ){
		if(%count=%mini.NaziZombies.getCount()){
			//Okay let get closest one.
			%min=999999999;
			%pos=%obj.getEyePoint();
			%forward=%obj.getEyeVector();
			%target=0;
			for(%i=0;%i<%count;%i++){
				%zombie=%mini.NaziZombies.getObject(%i);
				if(%zombie.getState() $= "Dead")
					continue;
				%zombiePos=%zombie.getEyePoint();
				
				//We need to see if they are looking at the zombie.
				%normal = vectorNormalize(vectorSub(%zombiePos,%pos));
				%dot = mACos(vectorDot(%forward,%normal));
				
				if(0 <= %dot && %dot <= 0.261){ //0-0.261 in radians would be 0-15 degrees.
					if(!containerRaycast(%pos,%zombiePos,$TypeMasks::fxBrickObjectType | $TypeMasks::StaticObjectType)){
						//In the 30 degrees frustrum, from 15 left to right and nothing in the way..
						%dist=NZ_Distance(%pos,%zombiePos);
						if(%dist < %min){
							%min=%dist;
							%target=%zombie;
						}
					}
				}
			}
			if(isObject(%target)){
				
				//aim the camera at the target brick
				%delta = vectorSub(%target.getEyePoint(), %pos);
				%deltaX = getWord(%delta, 0);
				%deltaY = getWord(%delta, 1);
				%deltaZ = getWord(%delta, 2);
				%deltaXYHyp = vectorLen(%deltaX SPC %deltaY SPC 0);

				%rotZ = mAtan(%deltaX, %deltaY) * -1; 
				%rotX = mAtan(%deltaZ, %deltaXYHyp);

				//this function should be called eulerToAngleAxis...
				%obj.setTransform(%obj.getPosition() SPC eulerRadToMatrix(%rotX SPC 0 SPC %rotZ));
				
			}
		}
	}
}

//PHD Flopper
datablock ShapeBaseImageData(PerkBottlePHDImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/PHDBottle.dts";

   colorShiftColor = "0.8 0.0 0.4 1.0";
};

function PerkBottlePHDImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottlePHDImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottlePHDImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/phd>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=2000;
	
	%cl.hasPHD=true;
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Stamin' up
datablock ShapeBaseImageData(PerkBottleSUImage : PerkBottleJGImage)
{
   // Basic Item properties
   shapeFile = "./PerkBottles/SUBottle.dts";

   colorShiftColor = "1.0 1.0 0.0 1.0";
};

function PerkBottleSUImage::OnMount(%this,%obj,%slot)
{
	Parent::OnMount(%this,%obj,%slot);
	%obj.hideNode("RHand");
	%obj.hideNode("RHook");
	%obj.playthread(1, armReadyRight);
	%obj.client.play2d(NZ_DrinkPerk);
}

function PerkBottleSUImage::onUnMount(%this,%obj,%slot)
{
	Parent::onUnMount(%this,%obj,%slot);
	%obj.playthread(1, root);
	%obj.unHideNode("ALL");
	if(isObject(%obj.client))
	{
		%obj.client.applyBodyParts();
		%obj.client.applyBodyColors();
	}
	else
	{
		applyDefaultCharacterPrefs(%obj);
	}
}

function PerkBottleSUImage::onDrank(%this,%obj,%slot){
	//This basically just set their variable and carry out the required function.
	%cl=%obj.client;
	%cl.PerksHUD=%cl.PerksHUD @ "<bitmap:Add-Ons/GM_NZ/su>";
	%cl.PerksCount++;
	
	if(%cl.NZ_FreePerk)
		%cl.NZ_FreePerk=false; //Set it back to false.
	else
		%cl.score-=2000;
	
	%cl.hasSU=true;
	//Update their playertype to stamin' up.
	%obj.changeDatablock(NZ_PlayerStaminArmor);
	//We don't need this perk anymore!
	%obj.unmountImage(%slot);
}

//Projectile and explosion.
datablock ParticleData(NZ_GrenadeExplosionParticle)
{
   dragCoefficient      = 8;
   gravityCoefficient   = -5;
   inheritedVelFactor   = 0.2;
   constantAcceleration = 0.0;
   lifetimeMS           = 700;
   lifetimeVarianceMS   = 300;
   textureName          = "base/data/particles/cloud";
   spinSpeed		= 10.0;
   spinRandomMin		= -50.0;
   spinRandomMax		= 50.0;
   colors[0]     = "0.9 0.7 0.0 0.9";
   colors[1]     = "0.9 0.5 0.3 0.9";
   colors[2]     = "0.5 0.5 0.5 0.0";

   sizes[0]      = 6.0;
   sizes[1]      = 11.25;
   sizes[2]      = 9.0;

   times[0] = 0.0;
   times[1] = 0.4;
   times[2] = 1.0;

   useInvAlpha = true;
};
datablock ParticleEmitterData(NZ_GrenadeExplosionEmitter)
{
   ejectionPeriodMS = 3;
   periodVarianceMS = 0;
   ejectionVelocity = 15;
   velocityVariance = 1.0;
   ejectionOffset   = 2.25;
   thetaMin         = 89;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "NZ_GrenadeExplosionParticle";
};

datablock ParticleData(NZ_GrenadeExplosionRingParticle)
{
   dragCoefficient      = 8;
   gravityCoefficient   = -0.5;
   inheritedVelFactor   = 0.2;
   constantAcceleration = 0.0;
   lifetimeMS           = 40;
   lifetimeVarianceMS   = 10;
   textureName          = "base/data/particles/star1";
   spinSpeed		= 10.0;
   spinRandomMin		= -500.0;
   spinRandomMax		= 500.0;
   colors[0]     = "1 0.5 0.0 0.5";
   colors[1]     = "0.9 0.0 0.0 0.0";
   sizes[0]      = 6;
   sizes[1]      = 9.75;

   useInvAlpha = false;
};
datablock ParticleEmitterData(NZ_GrenadeExplosionRingEmitter)
{
   lifeTimeMS = 50;

   ejectionPeriodMS = 1;
   periodVarianceMS = 0;
   ejectionVelocity = 5;
   velocityVariance = 0.0;
   ejectionOffset   = 2.25;
   thetaMin         = 0;
   thetaMax         = 180;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "NZ_GrenadeExplosionRingParticle";
};


datablock ParticleData(NZ_GrenadeExplosionChunkParticle)
{
   dragCoefficient      = 0;
   gravityCoefficient   = 3;
   inheritedVelFactor   = 0.2;
   constantAcceleration = 0.0;
   lifetimeMS           = 1400;
   lifetimeVarianceMS   = 1300;
   textureName          = "base/data/particles/chunk";
   spinSpeed		= 10.0;
   spinRandomMin		= -500.0;
   spinRandomMax		= 500.0;
   colors[0]     = "0.1 0.1 0.1 0.5";
   colors[1]     = "0.0 0.0 0.0 0.5";
   sizes[0]      = 0.525;
   sizes[1]      = 0;

   useInvAlpha = true;
};
datablock ParticleEmitterData(NZ_GrenadeExplosionChunkEmitter)
{
   lifeTimeMS = 25;

   ejectionPeriodMS = 1;
   periodVarianceMS = 0;
   ejectionVelocity = 25;
   velocityVariance = 0.0;
   ejectionOffset   = 2.25;
   thetaMin         = 0;
   thetaMax         = 180;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "NZ_GrenadeExplosionChunkParticle";
};


datablock ExplosionData(NZ_GrenadeExplosion)
{
   explosionShape = "";
   soundProfile = rocketExplodeSound;

   lifeTimeMS = 150;

   particleEmitter = NZ_GrenadeExplosionEmitter;
   particleDensity = 7.5;
   particleRadius = 0.15;

   emitter[0] = NZ_GrenadeExplosionRingEmitter;
   emitter[1] = NZ_GrenadeExplosionChunkEmitter;

   faceViewer     = true;
   explosionScale = "1 1 1";

   shakeCamera = true;
   camShakeFreq = "10.0 11.0 10.0";
   camShakeAmp = "3.0 10.0 3.0";
   camShakeDuration = 0.5;
   camShakeRadius = 20.0;

   // Dynamic light
   lightStartRadius = 5;
   lightEndRadius = 20;
   lightStartColor = "1 1 0 1";
   lightEndColor = "1 0 0 0";

   damageRadius = 6;
   radiusDamage = 200;

   impulseRadius = 0;
   impulseForce = 0;

   playerBurnTime = 0;
};


//Grenade image and projectile.
datablock ProjectileData(NZ_GrenadeProjectile)
{
   projectileShapeName = "./GrenadeProj.dts";
   directDamage        = 0;
   directDamageType = $DamageType::RocketDirect;
   radiusDamageType = $DamageType::RocketRadius;
   explosion           = NZ_GrenadeExplosion;
   bounceExplosion     = "";
   explodeOnDeath = true;

   brickExplosionRadius = 0;
   brickExplosionImpact = 0;             //destroy a brick if we hit it directly?
   brickExplosionForce  = 0;             
   brickExplosionMaxVolume = 0;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 0;  //max volume of bricks that we can destroy if they aren't connected to the ground (should always be >= brickExplosionMaxVolume)

   sound = "";

   muzzleVelocity      = 30;
   velInheritFactor    = 0;

   armingDelay         = 3000;
   lifetime            = 4000;
   fadeDelay           = 2000;
   bounceElasticity    = 0.35;
   bounceFriction      = 0.5;
   isBallistic         = true;
   gravityMod          = 1.0;


   hasLight    = false;

   uiName = "NZ Grenade"; 
};

datablock ShapeBaseImageData(NZ_GrenadeImage)
{
   // Basic Item properties
   shapeFile = "./Grenade.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 0;
   offset = "0 0 0";
   //eyeOffset = "0.1 0.2 -0.55";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = true;

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = ''; //This will not have it own item.
   ammo = " ";
   projectile = NZ_GrenadeProjectile;
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "0.06 0.31 0.17 1.000";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]			= "Activate";
	stateTimeoutValue[0]		= 0.1;
	stateTransitionOnTimeout[0]	= "Ready";
	stateSequence[0]		= "ready";
	stateSound[0]					= weaponSwitchSound;

	stateName[1]			= "Ready";
	stateTransitionOnTriggerDown[1]	= "Charge";
	stateAllowImageChange[1]	= true;
	
	stateName[2]                    = "Charge";
	stateTransitionOnTimeout[2]	= "Armed";
	stateTimeoutValue[2]            = 0.7;
	stateWaitForTimeout[2]		= false;
	stateTransitionOnTriggerUp[2]	= "AbortCharge";
	stateScript[2]                  = "onCharge";
	stateAllowImageChange[2]        = false;
	
	stateName[3]			= "AbortCharge";
	stateTransitionOnTimeout[3]	= "Ready";
	stateTimeoutValue[3]		= 0.3;
	stateWaitForTimeout[3]		= true;
	stateScript[3]			= "onAbortCharge";
	stateAllowImageChange[3]	= false;

	stateName[4]			= "Armed";
	stateTimeoutValue[4] = 0.1;
	stateScript[4] = "Cook";
	stateTransitionOnTimeout[4] = "Armed";
	stateTransitionOnTriggerUp[4]	= "Fire";
	stateAllowImageChange[4]	= false;

	stateName[5]			= "Fire";
	stateTransitionOnTimeout[5]	= "Ready";
	stateTimeoutValue[5]		= 0.5;
	stateFire[5]			= true;
	stateSequence[5]		= "fire";
	stateScript[5]			= "onFire";
	stateWaitForTimeout[5]		= true;
	stateAllowImageChange[5]	= false;
	stateSound[5]               = spearFireSound;
};

function NZ_GrenadeImage::onMount(%this, %obj, %slot){
	
	%obj.NZ_Cook=4.0;
	%obj.playThread(0,armReadyRight);
	
}

function NZ_GrenadeImage::onUnMount(%this,%obj,%slot){
	
	%obj.playThread(0,root);
	
}

function NZ_GrenadeImage::onCharge(%this, %obj, %slot)
{
	%obj.playthread(2, spearReady);
}

function NZ_GrenadeImage::Cook(%this,%obj,%slot){
	
	if(%obj.NZ_Cook > 0.0){
		%obj.NZ_Cook-=0.1;
	}else{
		//Allahu akbar!
		%p = new Projectile(){
			dataBlock=%this.projectile;
			initialPosition = %obj.getMuzzlePoint(%slot);
			initialVelocity="0 0 0";
			sourceObject=%obj;
			sourceSlot=%slot;
			client = %obj.client;
		};
		MissionCleanup.add(%p);
		%p.explode();
		
		//Unuse item and decrease grenade count since they just suicided...
		serverCmdUnUseTool(%obj.client);
		%obj.client.Grenades--;
	}
	
}

function NZ_GrenadeImage::onAbortCharge(%this, %obj, %slot)
{
	%obj.playthread(2, root);
	%obj.NZ_Cook=4.0;
}

function NZ_GrenadeImage::onFire(%this, %obj, %slot)
{
	%obj.playthread(2, spearThrow);
	
	//Unmount the weapon.
	serverCmdUnUseTool(%obj.client);
	
	%obj.client.Grenades--; //Decrease their grenade count.
	
	%projectile = %this.projectile;
	%spread = 0;
	%shellcount = 1;

	for(%shell=0; %shell<%shellcount; %shell++)
	{
		%vector = %obj.getMuzzleVector(%slot);
		%objectVelocity = %obj.getVelocity();
		%vector1 = VectorScale(%vector, %projectile.muzzleVelocity);
		%vector2 = VectorScale(%objectVelocity, %projectile.velInheritFactor);
		%velocity = VectorAdd(%vector1,%vector2);
		%x = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
		%y = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
		%z = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
		%mat = MatrixCreateFromEuler(%x @ " " @ %y @ " " @ %z);
		%velocity = MatrixMulVector(%mat, %velocity);

		%p = new (%this.projectileType)()
		{
			dataBlock = %projectile;
			initialVelocity = %velocity;
			initialPosition = %obj.getMuzzlePoint(%slot);
			sourceObject = %obj;
			sourceSlot = %slot;
			client = %obj.client;
		};
		MissionCleanup.add(%p);
		
		//One last thing! schedule explosion for grenade, based on their cook time. ;)
		%p.schedule((%obj.NZ_Cook*1000),"explode");
	}
	return;
}


//Monkey bomb image and projectile.
datablock ProjectileData(NZ_MonkeyBombProjectile)
{
   projectileShapeName = "./MonkeyBomb/BombMonkey.dts";
   directDamage        = 0;
   directDamageType = $DamageType::RocketDirect;
   radiusDamageType = $DamageType::RocketRadius;
   explosion           = "";
   bounceExplosion     = "";
   explodeOnDeath = false;

   brickExplosionRadius = 0;
   brickExplosionImpact = 0;             //destroy a brick if we hit it directly?
   brickExplosionForce  = 0;             
   brickExplosionMaxVolume = 0;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 0;  //max volume of bricks that we can destroy if they aren't connected to the ground (should always be >= brickExplosionMaxVolume)

   sound = "";

   muzzleVelocity      = 30;
   velInheritFactor    = 0;

   armingDelay         = 3000;
   lifetime            = 10000;
   fadeDelay           = 2000;
   bounceElasticity    = 0.35;
   bounceFriction      = 0.5;
   isBallistic         = true;
   gravityMod          = 1.0;


   hasLight    = false;

   uiName = "NZ Monkey Bomb Toy"; 
};


datablock ItemData(NZ_MonkeyBombItem)
{
	category = "Weapon";  // Mission editor category
	className = "Weapon"; // For inventory system

	 // Basic Item Properties
	shapeFile = "./MonkeyBomb/BombMonkey.dts";
	rotate = false;
	mass = 1;
	density = 0.2;
	elasticity = 0.2;
	friction = 0.6;
	emap = true;

	//gui stuff
	uiName = "Monkey Bomb";
	iconName = "./MonkeyBomb/icon_MonkeyBomb";
	doColorShift = true;
	colorShiftColor = "1 1 1 1.000";

	 // Dynamic properties defined by the scripts
	image = NZ_MonkeyBombImage;
	canDrop = true;
};


datablock ShapeBaseImageData(NZ_MonkeyBombImage)
{
   // Basic Item properties
   shapeFile = "./MonkeyBomb/BombMonkey.dts";
   emap = true;

   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 0;
   offset = "0 0 0";
   //eyeOffset = "0.1 0.2 -0.55";

   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = true;

   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";

   // Projectile && Ammo.
   item = NZ_MonkeyBombItem; //This will not have it own item.
   ammo = " ";
   projectile = NZ_MonkeyBombProjectile;
   projectileType = Projectile;

   //melee particles shoot from eye node for consistancy
   melee = false;
   //raise your arm up or not
   armReady = true;

   //casing = " ";
   doColorShift = true;
   colorShiftColor = "0.06 0.31 0.17 1.000";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]			= "Activate";
	stateTimeoutValue[0]		= 0.1;
	stateTransitionOnTimeout[0]	= "Charge";
	stateSequence[0]		= "ready";
	stateSound[0]					= weaponSwitchSound;
	
	stateName[1]                    = "Charge";
	stateTransitionOnTimeout[1]	= "Fire";
	stateTimeoutValue[1]            = 0.7;
	stateWaitForTimeout[1]		= true;
	//stateTransitionOnTriggerUp[2]	= "AbortCharge";
	stateScript[1]                  = "onCharge";
	stateAllowImageChange[1]        = false;

	stateName[2]			= "Fire";
	stateTransitionOnTimeout[2]	= "Charge";
	stateTimeoutValue[2]		= 0.5;
	stateFire[2]			= true;
	//stateSequence[2]		= "fire";
	stateScript[2]			= "onFire";
	stateWaitForTimeout[2]		= true;
	stateAllowImageChange[2]	= false;
	stateSound[2]               = spearFireSound;
};

function NZ_MonkeyBombImage::onMount(%this, %obj, %slot){
	
	%obj.playThread(0,armReadyRight);
	
	serverPlay3D("NZ_MonkeyQuote" @ getRandom(10),%obj.getPosition());
	
}

function NZ_MonkeyBombImage::onUnMount(%this,%obj,%slot){
	
	%obj.playThread(0,root);
	
}

function NZ_MonkeyBombImage::onCharge(%this, %obj, %slot)
{
	%obj.playthread(2, spearReady);
}

function NZ_MonkeyBombImage::onFire(%this, %obj, %slot)
{
	%obj.playthread(2, spearThrow);
	
	//Unmount the weapon.
	serverCmdUnUseTool(%obj.client);
	
	%obj.client.MonkeyBombs--; //Decrease their grenade count.
	
	//Play a random throwing effect.
	serverPlay3D("NZ_MonkeyThrow" @ getRandom(3),%obj.getPosition());
	
	Parent::onFire(%this, %obj, %slot);
}

function NZ_MonkeyBombCheck(%obj){
	if(isObject(%obj)){
		
		if(vectorLen(%obj.getVelocity()) < 0.1){
			
			%monkeyBomb = new AIPlayer(){
				dataBlock=PlayerMonkeyBomb;
				position=vectorAdd(%obj.getPosition(),"0 0 0.2");
				ownerPlayer=%obj.sourceObject;
				ownerClient=%obj.sourceObject.client;
				isMonkeyBomb=true;
				isNaziZombie=false;
			};
			MissionCleanup.add(%monkeyBomb);
			%monkeyBomb.client=%monkeyBomb;
			%monkeyBomb.playThread(0,"talk");
			//%monkeyBomb.setJumping(true);
			
			//Create it's light.
			%monkeyBomb.light = new fxLight(){
				dataBlock=NZ_MonkeyLight;
				position=%monkeyBomb.getHackPosition();
			};
			
			if(isObject(%mini=getMinigameFromObject(%obj.sourceObject)) && %mini.isNZ)
				%mini.NZ_MonkeyBombs.add(%monkeyBomb);
			
			%pos=%monkeyBomb.getHackPosition();
			serverPlay3D("NZ_MonkeySong" @ getRandom(1),%pos);
			//schedule(6000,0,"serverPlay3D","NZ_MonkeySong" @ %song,%pos);
			schedule(7000,0,"serverPlay3D","NZ_MonkeyExplode" @ getRandom(11),%pos);
			schedule(9000,0,"NZ_ExplodeMonkey",%monkeyBomb);
			
			%obj.delete();
			return;
		}
		
		schedule(100,0,"NZ_MonkeyBombCheck",%obj);
	}
}

//Monkey bomb version of grenade explosion and projectile.
datablock ExplosionData(NZ_MonkeyBombExplosion : NZ_GrenadeExplosion)
{
   damageRadius = 9; //50% extra range.
   radiusDamage = 500; //2.5x damage.
};


//Grenade image and projectile.
datablock ProjectileData(NZ_MonkeyBombKaboom : NZ_GrenadeProjectile)
{
	explosion = NZ_MonkeyBombExplosion;
   uiName = "NZ Monkey Bomb"; 
};

function NZ_ExplodeMonkey(%monkey){
	if(isObject(%monkey)){
		%p = new Projectile()
		{
			dataBlock = NZ_MonkeyBombKaboom;
			initialVelocity = "0 0 0";
			initialPosition = %monkey.getPosition();
			sourceObject = %monkey.ownerPlayer;
			sourceSlot = 0;
			client = %monkey.ownerClient;
		};
		MissionCleanup.add(%p);
		%p.setScale("1 1 1");
		%p.explode();
		
		%monkey.light.delete();
		%monkey.delete();
		
	}
}

package NZ_MonkeyBomb{
	
	function Projectile::onAdd(%obj, %a, %b)
	{
		Parent::onAdd(%obj, %a, %b);
		if(%obj.getDatablock() == NZ_MonkeyBombProjectile.getId())
		{
			NZ_MonkeyBombCheck(%obj);
		}
	}
	
	function NZ_MonkeyBombProjectile::onCollision(%this, %obj, %col, %fade, %pos, %normal){
		
		serverPlay3D("NZ_MonkeyBounce" @ getRandom(3),%pos);
		
		Parent::onCollision(%this, %obj, %col, %fade, %pos, %normal);
	}
	
};
activatePackage("NZ_MonkeyBomb");


//Monkey bomb playertype
datablock TSShapeConstructor(MonkeyBombDts)
{
	baseShape  = "./MonkeyBomb/BombMonkeyJump.dts";
	sequence0  = "./MonkeyBomb/BombMonkey_Root.dsq root";

	sequence1  = "./MonkeyBomb/BombMonkey_Root.dsq run";
	sequence2  = "./MonkeyBomb/BombMonkey_Root.dsq walk";
	sequence3  = "./MonkeyBomb/BombMonkey_Root.dsq back";
	sequence4  = "./MonkeyBomb/BombMonkey_Root.dsq side";

	sequence5  = "./MonkeyBomb/BombMonkey_Root.dsq crouch";
	sequence6  = "./MonkeyBomb/BombMonkey_Root.dsq crouchRun";
	sequence7  = "./MonkeyBomb/BombMonkey_Root.dsq crouchBack";
	sequence8  = "./MonkeyBomb/BombMonkey_Root.dsq crouchSide";

	sequence9  = "./MonkeyBomb/BombMonkey_Root.dsq look";
	sequence10 = "./MonkeyBomb/BombMonkey_Root.dsq headside";
	sequence11 = "./MonkeyBomb/BombMonkey_Root.dsq headUp";

	sequence12 = "./MonkeyBomb/MonkeyBomb_Root.dsq jump";
	sequence13 = "./MonkeyBomb/BombMonkey_Root.dsq standjump";
	sequence14 = "./MonkeyBomb/BombMonkey_Root.dsq fall";
	sequence15 = "./MonkeyBomb/BombMonkey_Root.dsq land";

	sequence16 = "./MonkeyBomb/BombMonkey_Root.dsq armAttack";
	sequence17 = "./MonkeyBomb/BombMonkey_Root.dsq armReadyLeft";
	sequence18 = "./MonkeyBomb/BombMonkey_Root.dsq armReadyRight";
	sequence19 = "./MonkeyBomb/MonkeyBomb_Root.dsq armReadyBoth";
	sequence20 = "./MonkeyBomb/BombMonkey_Root.dsq spearready";  
	sequence21 = "./MonkeyBomb/BombMonkey_Root.dsq spearThrow";

	sequence22 = "./MonkeyBomb/BombMonkey_Loop.dsq talk";

	sequence23 = "./MonkeyBomb/BombMonkey_Root.dsq death1"; 
	
	sequence24 = "./MonkeyBomb/BombMonkey_Root.dsq shiftUp";
	sequence25 = "./MonkeyBomb/BombMonkey_Root.dsq shiftDown";
	sequence26 = "./MonkeyBomb/BombMonkey_Root.dsq shiftAway";
	sequence27 = "./MonkeyBomb/BombMonkey_Root.dsq shiftTo";
	sequence28 = "./MonkeyBomb/BombMonkey_Root.dsq shiftLeft";
	sequence29 = "./MonkeyBomb/BombMonkey_Root.dsq shiftRight";
	sequence30 = "./MonkeyBomb/BombMonkey_Root.dsq rotCW";
	sequence31 = "./MonkeyBomb/BombMonkey_Root.dsq rotCCW";

	sequence32 = "./MonkeyBomb/BombMonkey_Root.dsq undo";
	sequence33 = "./MonkeyBomb/BombMonkey_Root.dsq plant";

	sequence34 = "./MonkeyBomb/BombMonkey_Root.dsq sit";

	sequence35 = "./MonkeyBomb/BombMonkey_Root.dsq wrench";

   sequence36 = "./MonkeyBomb/BombMonkey_Root.dsq activate";
   sequence37 = "./MonkeyBomb/BombMonkey_Root.dsq activate2";

   sequence38 = "./MonkeyBomb/BombMonkey_Root.dsq leftrecoil";
};

datablock PlayerData(PlayerMonkeyBomb : PlayerStandardArmor)
{
	shapeFile = "./MonkeyBomb/BombMonkeyJump.dts";
	minJetEnergy = 0;
	jetEnergyDrain = 0;
	canJet = 0;
	
	maxForwardSpeed = 0;
    maxBackwardSpeed = 0;
    maxSideSpeed = 0;

    maxForwardCrouchSpeed = 0;
    maxBackwardCrouchSpeed = 0;
    maxSideCrouchSpeed = 0;

    maxUnderwaterForwardSpeed = 0;
    maxUnderwaterBackwardSpeed = 0;
    maxUnderwaterSideSpeed = 0;
	
	boundingBox			= vectorScale("1.4 1.4 2", 4);
	crouchBoundingBox	= vectorScale("1.4 1.4 2", 4);

	jumpForce=305;
	
	uiName = "Monkey Bomb";
	showEnergyBar = false;
};


//Now for the worst bit about monkey bomb, SOUNDS EFFECTS :C
datablock AudioProfile(NZ_MonkeyQuote0)
{
  filename = "./MonkeyBomb/Sounds/YourNotSam.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote1)
{
  filename = "./MonkeyBomb/Sounds/YouLookFriendly.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote2)
{
  filename = "./MonkeyBomb/Sounds/WereBestestFriends.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote3)
{
  filename = "./MonkeyBomb/Sounds/ThatTickles.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote4)
{
  filename = "./MonkeyBomb/Sounds/LetsPlay.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote5)
{
  filename = "./MonkeyBomb/Sounds/LetsBeFriends.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote6)
{
  filename = "./MonkeyBomb/Sounds/IWannaPlay.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote7)
{
  filename = "./MonkeyBomb/Sounds/ImMrMonkey.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote8)
{
  filename = "./MonkeyBomb/Sounds/ILoveYou.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote9)
{
  filename = "./MonkeyBomb/Sounds/HelloFriend.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyQuote10)
{
  filename = "./MonkeyBomb/Sounds/Hello.wav";
  description = AudioClose3d;
  preload = true;
};

//Throw sounds
datablock AudioProfile(NZ_MonkeyThrow0)
{
  filename = "./MonkeyBomb/Sounds/Throw0.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyThrow1)
{
  filename = "./MonkeyBomb/Sounds/Throw1.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyThrow2)
{
  filename = "./MonkeyBomb/Sounds/Throw2.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyThrow3)
{
  filename = "./MonkeyBomb/Sounds/Throw3.wav";
  description = AudioClose3d;
  preload = true;
};

//Song
datablock AudioProfile(NZ_MonkeySong0)
{
  filename = "./MonkeyBomb/Sounds/Song1.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeySong1)
{
  filename = "./MonkeyBomb/Sounds/Song2.wav";
  description = AudioClose3d;
  preload = true;
};

//Exploding before
datablock AudioProfile(NZ_MonkeyExplode0)
{
  filename = "./MonkeyBomb/Sounds/ThisWasFun.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode1)
{
  filename = "./MonkeyBomb/Sounds/PlayTimesOver.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode2)
{
  filename = "./MonkeyBomb/Sounds/LifeIsSoCruel.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode3)
{
  filename = "./MonkeyBomb/Sounds/IsThisTheEnd.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode4)
{
  filename = "./MonkeyBomb/Sounds/IllMissYou.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode5)
{
  filename = "./MonkeyBomb/Sounds/IJustStartedToLive.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode6)
{
  filename = "./MonkeyBomb/Sounds/IHopeWeMeetAgain.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode7)
{
  filename = "./MonkeyBomb/Sounds/IDontWannaLeave.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode8)
{
  filename = "./MonkeyBomb/Sounds/HereIComeSam.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode9)
{
  filename = "./MonkeyBomb/Sounds/GetReadyForASurprise.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode10)
{
  filename = "./MonkeyBomb/Sounds/DontForgotME.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyExplode11)
{
  filename = "./MonkeyBomb/Sounds/ByeByeZombies.wav";
  description = AudioClose3d;
  preload = true;
};

//Bounce sound.
datablock AudioProfile(NZ_MonkeyBounce0)
{
  filename = "./MonkeyBomb/Sounds/Bounce0.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyBounce1)
{
  filename = "./MonkeyBomb/Sounds/Bounce1.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyBounce2)
{
  filename = "./MonkeyBomb/Sounds/Bounce2.wav";
  description = AudioClose3d;
  preload = true;
};
datablock AudioProfile(NZ_MonkeyBounce3)
{
  filename = "./MonkeyBomb/Sounds/Bounce3.wav";
  description = AudioClose3d;
  preload = true;
};
