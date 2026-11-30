//IGNORE THIS STATIC LASER SHAPE
//THIS WAS FOR DEBUGGING MY NAVMESH GENERATOR
//SEEING IF IT CONNECTED CORRECTLY AND ALL.
datablock StaticShapeData(LaserShape)
{
  shapeFile = "./Laser.dts";
};

function CreateLaser(%posA,%posB,%color){
	
	//Create a new static laser.
	%laser=new staticShape(){
		datablock=LaserShape;
	};
	
	//Calculating the scale and vector shit, then applying it...
	
	//First find the mid point, which is simple...
	%midPoint=vectorScale(vectorAdd(%posA,%posB),0.5);
	
	//Now working out the rotation vector, and shit...
    %vector = vectorNormalize(vectorSub(%posB, %posA));

    %xyz = vectorNormalize(vectorCross("1 0 0", %vector));
    %u = mACos(vectorDot("1 0 0", %vector)) * -1;

    %laser.setTransform(%midPoint SPC %xyz SPC %u);
    %laser.setScale(vectorDist(%posA, %posB) SPC "1 1");
    %laser.setNodeColor("ALL",%color);
	
	MissionCleanup.add(%laser);
	
	return %laser;
	
}

function DebugChunk(%mini,%chunk){
	
	//Just incase some idiot enabled debug mode while in mini...
	if(!isObject(%mini.NZ_Lasers))
		%mini.NZ_Lasers=new SimGroup();
	
	while(%mini.NZ_Lasers.getCount())
		%mini.NZ_Lasers.getObject(0).delete();
	
	for(%i=0;%i<%chunk.count;%i++){
		%node=%chunk.nodes[%i];
		%pos=%node.getPosition();
		for(%n=0;%n<%node.neighboursCount;%n++)
			%mini.NZ_Lasers.add(CreateLaser(%pos,%node.neighbours[%n].getPosition(),%chunk.laserColor));
	}
	
	%mini.NZ_PreviousChunk=%chunk;
	
}

//Jingle stuff here!
function fxDTSBrick::createJingle(%this){
	
	//check before hand does it have an audioemitter
	if(isObject(%this.audioEmitter)){
		%this.audioEmitter.delete();
	}
	
	if(!isObject(%this.getDatablock().jingle)){
		//Just incase if they forgot to enable it, just return.
		//Since the jingle doesn't exist.
		return;
	}
	%this.audioEmitter = new AudioEmitter(moddedMusic)
	{
		position = %this.getTransform();
		profile = %this.getDataBlock().jingle;
		useProfileDescription = false;
		description = "";
		type = "0";
		volume = "1";
		outsideAmbient = "1";
		ReferenceDistance = "4";
		maxDistance = "3";
		isLooping = "1";
	};
	missionCleanup.add(%this.audioEmitter);
	
}

function NZ_HellHoundVoice(%mini){
	for(%i=0;%i<%mini.numMembers;%i++){
		%mini.member[%i].play2d(NZ_FetchMeTheirSoulsSound);
	}
}

function NZ_PlayEasterEgg(%mini){
	%mini.NZ_EasterEggAudioEmitter = new AudioEmitter(moddedMusic)
	{
		position = "0 0 0 1 0 0 0";
		profile = "musicData_" @ strReplace(strReplace(%mini.NZ_EasterEggSong," ","_"),"-","DASH");
		useProfileDescription = false;
		description = "";
		type = "0";
		volume = "1";
		outsideAmbient = "1";
		ReferenceDistance = "4";
		maxDistance = "9001";
		isLooping = "0";
		is3D = "0";
	};
	MissionCleanup.add(%mini.NZ_EasterEggAudioEmitter);
}

//When mini is started.
function Slayer_NZ_onModeStart(%mini)
{
	%mini.isNZ=true;
	%mini.NZStage=0;
	%mini.Round=1;
	%mini.HellHoundRound=getRandom(5,7);
	%mini.ZombieCount=0;
	%mini.Gameover=false;
	%mini.NaziZombies=new SimGroup();
	%mini.NZ_SpawnNodes=new SimSet();
	%mini.NZ_HellSpawnNodes=new SimSet();
	%mini.NZ_NodeGroups=new SimSet();
	%mini.NZ_Barricades=new SimSet();
	%mini.NZ_Stores=new SimSet();
	%mini.NZ_BoxLocations=new SimSet();
	%mini.MysteryBox="";
	%mini.NZ_Doors=new SimSet();
	%mini.NZ_SoloQR=3;
	%mini.NZ_TeddyBears=new SimSet();
	%mini.NZ_MonkeyBombs=new SimSet();
	%mini.NZ_EasterEggAudioEmitter="";
	
	//Power ups.
	%mini.NZ_Powerups=new SimSet();
	
	//Perk-a-cola shops
	%mini.NZ_JuggernogShop="";
	%mini.NZ_DoubletapShop="";
	%mini.NZ_SpeedcolaShop="";
	%mini.NZ_QuickreviveShop="";
	%mini.NZ_MulekickShop="";
	%mini.NZ_DeadshotShop="";
	%mini.NZ_PHDFlopperShop="";
	%mini.NZ_StaminUpShop="";
	%mini.NZ_PackAPunchShop="";
	%mini.NZ_BowieKnifeShop="";
	
	//First get the brickgroup of minigame's owner.
	//We doing by BLID cuz the host may not be on the server when doing so.
	%brickGroup="BrickGroup_" @ %mini.creatorBLID;
	
	//Start going through the bricks and get all the stuff we need
	for(%i=0;%i<%brickGroup.getCount();%i++){
		%brick=%brickGroup.getObject(%i);
		%brickData=%brick.getDatablock();
		if(%brickData == NZ_ZombieSpawn.getId()){
			%mini.NZ_SpawnNodes.add(%brick);
		}
		if(%brickData == NZ_HellHoundSpawn.getId()){
			%mini.NZ_HellSpawnNodes.add(%brick);
		}
		if(%brickData.isNZNode){
			%existGroup=false;
			%name=%brick.getName();
			
			for(%g=0;%g<%mini.NZ_NodeGroups.getCount();%g++){
				%group=%mini.NZ_NodeGroups.getObject(%g);
				if(%name $= %group.id){
					%existGroup=%group;
					break;
				}
			}
			
			if(!%existGroup){
				%simObject=new SimObject(){
					id=%name;
					position="0 0 0";
					laserColor=getRandom(10)*0.1 SPC getRandom(10)*0.1 SPC getRandom(10)*0.1 SPC "1";
					isEnabled=true;
					count=0;
					groupCount=0;
					F=0;
					G=0;
					H=0;
					P="";
				};
				//%simObject.nodes=new SimSet();
				%simObject.nodes[%simObject.count] = %brick;
				%simObject.count++;
				%mini.NZ_NodeGroups.add(%simObject);
				%brick.group=%simObject;
			}else{
				%existGroup.nodes[%existGroup.count] = %brick;
				%existGroup.count++;
				%brick.group=%existGroup;
			}
		}
		if(%brickData == NZ_ZombieBarrier.getId()){
			%mini.NZ_Barricades.add(%brick);
		}
		if(%brickData == NZ_ItemStore.getId()){
			if(isObject(%item=%brick.item) && (%cost=%brick.getName()) !$= ""){
				%brick.itemStore=%item.getDatablock();
				%brick.cost=strReplace(%cost,"_","");
				%mini.NZ_Stores.add(%brick);
			}
		}
		if(%brickData.isMystery){
			%mini.NZ_BoxLocations.add(%brick);
		}
		//Perk-a-colas
		if(%brickData == NZ_Juggernog.getId() && %mini.NZ_JuggernogShop $= ""){
			%mini.NZ_JuggernogShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_Doubletap.getId() && %mini.NZ_DoubletapShop $= ""){
			%mini.NZ_DoubletapShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_Speedcola.getId() && %mini.NZ_SpeedcolaShop $= ""){
			%mini.NZ_SpeedcolaShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_Quickrevive.getId() && %mini.NZ_QuickreviveShop $= ""){
			%mini.NZ_QuickreviveShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_Mulekick.getId() && %mini.NZ_MulekickShop $= ""){
			%mini.NZ_MulekickShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_Deadshot.getId() && %mini.NZ_DeadshotShop $= ""){
			%mini.NZ_DeadshotShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_PHDFlopper.getId() && %mini.NZ_PHDFlopperShop $= ""){
			%mini.NZ_PHDFlopperShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_StaminUp.getId() && %mini.NZ_StaminUpShop $= ""){
			%mini.NZ_StaminUpShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_PackAPunch.getId() && %mini.NZ_PackAPunchShop $= ""){
			%mini.NZ_PackAPunchShop=%brick;
			%brick.createJingle();
		}
		if(%brickData == NZ_BowieKnifeStore.getId() && %mini.NZ_BowieKnifeShop $= ""){
			%mini.NZ_BowieKnifeShop=%brick;
		}
		if(%brickData == NZ_DoorStore.getId()){
			%brick.isEnabled=true;
			%name=%brick.getName();
			%brick.cost=firstWord(strReplace(getSubStr(%name,1,strLen(%name)),"_"," "));
			%mini.NZ_Doors.add(%brick);
		}
		if(%brickData == NZ_TeddyBear.getId()){
			%brick.isEnabled=true;
			//Make our teddy.
			%brick.teddy=new StaticShape(){
				datablock=TeddyBearShape;
				scale="0.1 0.1 0.1";
			};
			MissionCleanup.add(%brick.teddy);
			%transform=%brick.getTransform();
			%brick.teddy.setTransform(vectorAdd(getWords(%transform,0,2),"0 0 -0.6") SPC getWords(%transform,3,6));
			%mini.NZ_TeddyBears.add(%brick);
		}
		
	}
	
	//We are doing total variables as it is better to store total
	//Rather than constantly using getCount.
	//Beside, it is more optimize doing this way...
	%mini.NZ_TotalSpawns=%mini.NZ_SpawnNodes.getCount();
	%mini.NZ_TotalHellSpawns=%mini.NZ_HellSpawnNodes.getCount();
	%mini.NZ_TotalGroups=%mini.NZ_NodeGroups.getCount();
	%mini.NZ_TotalBarricades=%mini.NZ_Barricades.getCount();
	%mini.NZ_TotalStores=%mini.NZ_Stores.getCount();
	%mini.NZ_MysteryTotal=%mini.NZ_BoxLocations.getCount();
	%mini.NZ_TotalDoors=%mini.NZ_Doors.getCount();
	%mini.NZ_TotalPowerups=0;
	%mini.NZ_TotalTeddyBears=%mini.NZ_TeddyBears.getCount();
	
	%mini.NZ_InstaKill=%mini.NZ_DoublePoints=%mini.NZ_FireSale=0; //Do this shit.
	
	//For now...
	if(%mini.NZ_DebugMode)
		%mini.NZ_PreviousChunk="";
	
	//Time to setup a navmesh, i think...
	for(%g=0;%g<%mini.NZ_TotalGroups;%g++){
		
		%group=%mini.NZ_NodeGroups.getObject(%g);
		//%group.count=%group.nodes.getCount();
		
		for(%i=0;%i<%group.count;%i++){
			
			%node=%group.nodes[%i];
			%node.neighboursCount=0;
			
			%nodePos=%node.getPosition();
			%nodeZ=getWord(%nodePos,2);
			
			%group.position=vectorAdd(%group.position,%nodePos);
			
			//Start scanning.
			%data=%node.getDatablock();
			initContainerBoxSearch(vectorAdd(%nodePos,%data.offset),%data.SearchBox,$TypeMasks::fxBrickAlwaysObjectType);
			while(isObject(%neighbour=containerSearchNext())){
				
				if(!%neighbour.getDatablock().isNZNode || %neighbour == %node)
					continue; //If it is not a node. IGNORE, saves performance drastically.
				
				//Get data about this neighbour. (Node, so it is not stalking...)
				%neighPos=%neighbour.getPosition();
				//Differ in Z axis, allow us to determine what test to do.
				%diffZ=getWord(%neighPos,2)-%nodeZ;
				
				//Start doing 3 test, based on Z different.
				if(%box $= "4 4 3.6"){
					if(%diffZ <= -0.3){
						%raycast=containerRaycast(vectorAdd(%neighPos,"0 0" SPC %diffZ*-1),%nodePos,$TypeMasks::fxBrickObjectType);
					}else{
						%raycast=containerRaycast(%nodePos,%neighPos,$TypeMasks::fxBrickObjectType);
					}
				}else{
					if(%diffZ >= 0.3){
						%raycast=containerRaycast(vectorAdd(%nodePos,"0 0" SPC %diffZ),%neighPos,$TypeMasks::fxBrickObjectType);
					}else if(%diffZ <= -0.3){
						%raycast=containerRaycast(vectorAdd(%neighPos,"0 0" SPC %diffZ*-1),%nodePos,$TypeMasks::fxBrickObjectType);
					}else{
						%raycast=containerRaycast(%nodePos,%neighPos,$TypeMasks::fxBrickObjectType);
					}
				}
				
				//If the raycast got something. it means,
				//there is a interruption within the path, so dont add.
				//It pass all the test. therefore it is safe to assume a suitable path.
				if(!%raycast){
					//if($NZ::NavMeshDebug){
					//	if(%box $= "4 4 3.6" && %diffZ <= -0.3){
					//		%mini.NZ_Lasers.add(CreateLaser(%nodePos,getWords(%neighPos,0,1) SPC getWord(%nodePos,2),%group.laserColor));
					//		%mini.NZ_Lasers.add(CreateLaser(getWords(%neighPos,0,1) SPC getWord(%nodePos,2),%neighPos,%group.laserColor));
					//	}else{
					//		%mini.NZ_Lasers.add(CreateLaser(%nodePos,%neighPos,%group.laserColor));
					//	}
					//}
					
					%node.neighbours[%node.neighboursCount]=%neighbour;
					//%node.neighboursDist[%node.neighboursCount]=vectorDist(%nodePos,%neighPos);
					%node.neighboursCount++;
					
					if(%node.group != %neighbour.group){
						
						//Okay, neighbouring group...
						//Determine whether to add.
						%add=true;
						for(%k=0;%k<%group.groupCount;%k++){
							if(%neighbour.group == %group.groupNeighbours[%k]){
								%add=false;
								break;
							}
						}
						
						if(%add){
							%group.groupNeighbours[%group.groupCount]=%neighbour.group;
							%group.groupCount++;
						}
						
					}
					
				}
			}
			
		}
		%group.position=vectorScale(%group.position,1/%group.count);
	}
	
	//Go through it once more, just to get an more accurate result of group nodes.
	for(%g=0;%g<%mini.NZ_TotalGroups;%g++){
		%group=%mini.NZ_NodeGroups.getObject(%g);
		
		//While we are at it, calculate distance from node to node.
		for(%i=0;%i<%group.count;%i++){
			%node=%group.nodes[%i];
			%nodePos=%node.getPosition();
			for(%ng=0;%ng<%mini.NZ_TotalGroups;%ng++){
				%neighGroup=%mini.NZ_NodeGroups.getObject(%ng);
				for(%n=0;%n<%neighGroup.count;%n++){
					%neighbour=%neighGroup.nodes[%n];
					if(%node != %neighbour)
						%node.NZ_DistanceTo[%neighbour]=vectorDist(%nodePos,%neighbour.getPosition());
				}
				
				//While we got other group let do distance too.
				if(%group != %neighGroup)
					%group.NZ_DistanceTo[%neighGroup]=vectorDist(%group.position,%neighGroup.position);
				
			}
		}
	}
	
	for(%i=0;%i<%mini.NZ_TotalBarricades;%i++){
		%barricade=%mini.NZ_Barricades.getObject(%i);
		for(%p=0;%p<5;%p++){
			if(isObject(%barricade.planks[%p])){
				%barricade.planks[%p].delete();
			}
		}
		
		if(isObject(%barricade.AntiBarrier))
			%barricade.AntiBarrier.delete();
		
		%barricade.setupPlanks(%mini);
		
	}
	
	
	//Spawn in the mystery box!
	if(%mini.NZ_MysteryTotal){
		%location="";
		for(%i=0;%i<%mini.NZ_MysteryTotal;%i++){
			%box=%mini.NZ_BoxLocations.getObject(%i);
			if(%box.getDataBlock() == NZ_MysteryBoxStart.getId()){
				%location=%box;
				break;
			}
		}
		
		if(!isObject(%location)){
			%location=%mini.NZ_BoxLocations.getObject(getRandom(%mini.NZ_MysteryTotal-1));
		}
		
		%boxBase=new StaticShape(){
			datablock=MysteryBoxCloseShape;
			minigame=%mini;
			ready=true;
			weaponReady=false;
			weapon="";
			buyer="";
			count=getRandom(8,15);
			prevSpawn=%location;
		};
		MissionCleanup.add(%boxBase);
		%location.MysteryBox = %mini.MysteryBox = %boxBase;
		%boxBase.setTransform(%location.getTransform());
		
		//we need to create a light object.
		%boxBase.light=new fxLight(){
			datablock=NZ_BoxLight;
			position=%boxBase.getPosition();
		};
		MissionCleanup.add(%boxBase.light);
		
		NZ_MysteryItemsUpdate(); //Update it just in case.
		
		//Place a bunch of teddies everywhere.
		for(%i=0;%i<%mini.NZ_MysteryTotal;%i++){
			%box=%mini.NZ_BoxLocations.getObject(%i);
			if(%box != %location){
				%teddy=new StaticShape(){
					datablock=TeddyBearShape;
					scale="0.1 0.1 0.1";
				};
				MissionCleanup.add(%teddy);
				%teddy.setTransform(%box.getTransform());
				%box.teddy=%teddy;
			}
		}
		
	}
	
	
	%mini.NZTick=schedule(50,0,Slayer_NZ_Tick,%mini);
	%mini.NZStageChange="";
}

//When mini is ended
function Slayer_NZ_onModeEnd(%mini)
{
	if(isEventPending(%mini.NZTick))
		cancel(%mini.NZTick);
	
	if(isEventPending(%mini.NZStageChange))
		cancel(%mini.NZStageChange);
	
	%mini.isNZ="";
	
	while(%mini.NaziZombies.getCount()){
		%zombie=%mini.NaziZombies.getObject(0);
		//%zombie.path.delete();
		%zombie.delete();
	}
	%mini.NaziZombies.delete();
	%mini.NaziZombies="";
	
	%mini.NZ_SpawnNodes.delete();
	%mini.NZ_SpawnNodes="";
	%mini.NZ_HellSpawnNodes.delete();
	%mini.NZ_HellSpawnNodes="";
	%mini.NZ_Stores.delete();
	%mini.NZ_Stores="";
	
	if(isObject(%mini.NZ_Lasers)){
		%mini.NZ_Lasers.delete();
		%mini.NZ_Lasers="";
		%mini.NZ_PreviousChunk="";
	}
	
	
	//Remove the neighbouring, since they may ended it to update the path nodes.
	//While we are at it, clear all distances from node to node.
	for(%g=0;%g<%mini.NZ_TotalGroups;%g++){
		%group=%mini.NZ_NodeGroups.getObject(%g);
		
		//While we are at it, calculate distance from node to node.
		for(%i=0;%i<%group.count;%i++){
			%node=%group.nodes[%i];
			%nodePos=%node.getPosition();
			for(%ng=0;%ng<%mini.NZ_TotalGroups;%ng++){
				%neighGroup=%mini.NZ_NodeGroups.getObject(%ng);
				for(%n=0;%n<%neighGroup.count;%n++){
					%neighbour=%neighGroup.nodes[%n];
					if(%node != %neighbour)
						%node.NZ_DistanceTo[%neighbour]="";
				}
				
				//While we got other group let do distance too.
				if(%group != %neighGroup)
					%group.NZ_DistanceTo[%neighGroup]="";
				
			}
		}
	}
	
	//Okay let clear neighbouring.
	//Go through it once more, just to get an more accurate result of group nodes.
	for(%g=0;%g<%mini.NZ_TotalGroups;%g++){
		%group=%mini.NZ_NodeGroups.getObject(%g);
		
		//While we are at it, calculate distance from node to node.
		for(%i=0;%i<%group.count;%i++){
			%node=%group.nodes[%i];
			for(%n=0;%n<%node.neighboursCount;%n++)
				%node.neighbours[%n]="";
		}
		
		for(%n=0;%n<%group.groupCount;%n++)
			%group.groupNeighbours[%n]="";
		
	}
	
	//Okay we are good, we can delete the simobjects...
	for(%i=%mini.NZ_TotalGroups-1;%i>-1;%i--)
		%mini.NZ_NodeGroups.getObject(%i).delete();
	
	
	deleteVariables("$NZ_CachedPath" @ %mini @ "*"); //Delete the minigame's cached paths, we don't need it anymore.
	
	while(%mini.NZ_Barricades.getCount()){
		%barricade=%mini.NZ_Barricades.getObject(0);
		for(%i=0;%i<5;%i++){
			if(isObject(%plank=%barricade.planks[%i])){
				%plank.delete();
			}
		}
		
		if(isObject(%barricade.AntiBarrier))
			%barricade.AntiBarrier.delete();
		
		%mini.NZ_Barricades.remove(%barricade);
	}
	%mini.NZ_Barricades.delete();
	%mini.NZ_Barricades="";
	
	
	//Lately, we check all the jingles :)
	if(isObject(%mini.NZ_JuggernogShop) && isObject(%mini.NZ_JuggernogShop.audioEmitter)){
		%mini.NZ_JuggernogShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_SpeedcolaShop) && isObject(%mini.NZ_SpeedcolaShop.audioEmitter)){
		%mini.NZ_SpeedcolaShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_DoubletapShop) && isObject(%mini.NZ_DoubletapShop.audioEmitter)){
		%mini.NZ_DoubletapShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_QuickreviveShop) && isObject(%mini.NZ_QuickreviveShop.audioEmitter)){
		%mini.NZ_QuickreviveShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_MulekickShop) && isObject(%mini.NZ_MulekickShop.audioEmitter)){
		%mini.NZ_MulekickShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_DeadshotShop) && isObject(%mini.NZ_DeadshotShop.audioEmitter)){
		%mini.NZ_DeadshotShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_StaminUpShop) && isObject(%mini.NZ_StaminUpShop.audioEmitter)){
		%mini.NZ_StaminUpShop.audioEmitter.delete();
	}
	if(isObject(%mini.NZ_PHDFlopperShop) && isObject(%mini.NZ_PHDFlopperShop.audioEmitter)){
		%mini.NZ_PHDFlopperShop.audioEmitter.delete();
	}
	//Do the same, but for pack-a-punch
	if(isObject(%mini.NZ_PackAPunchShop) && isObject(%mini.NZ_PackAPunchShop.audioEmitter)){
		%mini.NZ_PackAPunchShop.audioEmitter.delete();
	}
	
	%mini.NZ_BowieKnifeShop="";
	
	%mini.MysteryBox = "";
	
	for(%i=%mini.NZ_MysteryTotal-1;%i>-1;%i--){
		%box=%mini.NZ_BoxLocations.getObject(%i);
		if(isObject(%box.teddy))
			%box.teddy.delete();
		if(isObject(%box.MysteryBox)){
			if(isObject(%box.MysteryBox.weapon))
				%box.MysteryBox.weapon.delete();
			if(isObject(%box.MysteryBox.light))
				%box.MysteryBox.light.delete();
			//%box.MysteryBox.lid.delete();
			%box.MysteryBox.delete();
		}
	}
	
	%mini.NZ_Doors.delete();
	
	%mini.NZ_InstaKill=%mini.NZ_DoublePoints=0;
	while(%mini.NZ_TotalPowerups){
		%powerup=%mini.NZ_Powerups.getObject(0);
		%powerup.emitterNode.delete();
		%powerup.delete();
		%mini.NZ_TotalPowerups--;
	}
	
	for(%i=0;%i<%mini.NZ_TotalTeddyBears;%i++)
		if(isObject(%teddy=%mini.NZ_TeddyBears.getObject(%i).teddy))
			%teddy.delete();
	
	if(isObject(%mini.NZ_EasterEggAudioEmitter))
		%mini.NZ_EasterEggAudioEmitter.delete();
	
	//Get rid of all monkey bombs
	while(%mini.NZ_MonkeyBombs.getCount()){
		%monkey=%mini.NZ_MonkeyBombs.getObject(0);
		%monkey.light.delete();
		%monkey.delete();
	}
	%mini.NZ_MonkeyBombs.delete();
	
	//Make all the total count just ""
	%mini.NZ_TotalGroups=%mini.NZ_TotalDoors=%mini.NZ_MysteryTotal=%mini.NZ_TotalBarricades=%mini.NZ_TotalSpawns=%mini.NZ_TotalHellSpawns=%mini.NZ_TotalStores=%mini.NZ_TotalPowerups="";
}

//Before we completely reset the mini
function Slayer_NZ_preReset(%mini,%client)
{
	if(isEventPending(%mini.NZTick))
		cancel(%mini.NZTick);
	
	if(isEventPending(%mini.NZStageChange))
		cancel(%mini.NZStageChange);
	
	//Get rid of all zombies.
	while(%mini.NaziZombies.getCount()){
		%zombie=%mini.NaziZombies.getObject(0);
		//%zombie.path.delete();
		%zombie.delete();
	}
	
	for(%i=0;%i<%mini.NZ_TotalBarricades;%i++){
		%barricade=%mini.NZ_Barricades.getObject(%i);
		for(%p=0;%p<5;%p++){
			if(isObject(%barricade.planks[%p])){
				%barricade.planks[%p].delete();
			}
		}
		
		if(isObject(%barricade.AntiBarrier))
			%barricade.AntiBarrier.delete();
		
		%barricade.setupPlanks(%mini);
	}
	
	for(%i=0;%i<%mini.NZ_TotalDoors;%i++)
		%mini.NZ_Doors.getObject(%i).isEnabled=true;
	
	%mini.NZ_InstaKill=%mini.NZ_DoublePoints=0;
	while(%mini.NZ_TotalPowerups){
		%powerup=%mini.NZ_Powerups.getObject(0);
		%powerup.emitterNode.delete();
		%powerup.delete();
		%mini.NZ_TotalPowerups--;
	}
	
	%mini.NZ_FireSale=0;
	for(%i=%mini.NZ_MysteryTotal-1;%i>-1;%i--){
		%box=%mini.NZ_BoxLocations.getObject(%i);
		if(%box.MysteryBox != %mini.MysteryBox){
			if(isObject(%MysteryBox=%box.MysteryBox)){
				%MysteryBox.light.delete();
				%MysteryBox.weapon.delete();
				%MysteryBox.lid.delete();
				%MysteryBox.delete();
				
				%teddy=new StaticShape(){
					datablock=TeddyBearShape;
					scale="0.1 0.1 0.1";
				};
				MissionCleanup.add(%teddy);
				%teddy.setTransform(%box.getTransform());
				%box.teddy=%teddy;
				%box.MysteryBox="";
				
			}
		}
	}
	
	for(%i=0;%i<%mini.NZ_TotalTeddyBears;%i++){
		%teddy=%mini.NZ_TeddyBears.getObject(%i);
		%teddy.isEnabled=true;
		%teddy.teddy.unhideNode("ALL");
	}
	
	while(%mini.NZ_MonkeyBombs.getCount()){
		%monkey=%mini.NZ_MonkeyBombs.getObject(0);
		%monkey.light.delete();
		%monkey.delete();
	}
	
	if(isObject(%mini.NZ_EasterEggAudioEmitter))
		%mini.NZ_EasterEggAudioEmitter.delete();
	
	NZ_MysteryItemsUpdate(); //Update it just in case.
	
}

//After reseting the mini
function Slayer_NZ_postReset(%mini,%client)
{
	
	%mini.Round=1;
	%mini.HellHoundRound=getRandom(5,7);
	%mini.NZStage=0;
	%mini.ZombieCount=0;
	%mini.NZ_SoloQR=3;
	%mini.Gameover=false;
	
	//Reset all clients.
	for(%i=0;%i<%mini.numMembers;%i++){
		%client=%mini.member[%i];
		%client.isNaziZombie=false;
		%client.score=%mini.NZ_StartingScore;
		%client.hasBowieKnife=false;
		%client.Downed=false;
		%client.hasQR=false;
		%client.hasSC=false;
		%client.hasDT=false;
		%client.hasJG=false;
		%client.hasPHD=false;
		%client.hasDS=false;
		%client.hasSU=false;
		%client.hasMK=false;
		%client.PerksHUD="";
		%client.PerksCount=0;
		%client.Downed=false;
		%client.Reviving=false;
		%client.ReviveTarget="";
		%client.ReviveSchedule="";
		%client.Grenades=0;
		%client.hasMonkeyBomb=false;
		%client.MonkeyBombs=0;
	}
	
	%mini.NZTick=schedule(100,0,Slayer_NZ_Tick,%mini);
}

//Client spawns.
function Slayer_NZ_onPlayerSpawn(%mini,%client){
	//Reset their status.
	%client.hasBowieKnife=false;
	%client.hasQR=false;
	%client.hasSC=false;
	%client.hasDT=false;
	%client.hasJG=false;
	%client.hasPHD=false;
	%client.hasDS=false;
	%client.hasSU=false;
	%client.hasMK=false;
	%client.PerksHUD="";
	%client.PerksCount=0;
	%client.Downed=false;
	%client.Reviving=false;
	%client.ReviveTarget="";
	%client.ReviveSchedule="";
	%client.Grenades=0;
	%client.hasMonkeyBomb=false;
	%client.MonkeyBombs=0;
}

//Client joins the mini
function Slayer_NZ_onJoin(%mini,%client)
{
	%client.score=%mini.NZ_StartingScore;
	%client.isNaziZombie=false;
	%client.hasBowieKnife=false;
	%client.hasQR=false;
	%client.hasSC=false;
	%client.hasDT=false;
	%client.hasJG=false;
	%client.hasPHD=false;
	%client.hasDS=false;
	%client.hasSU=false;
	%client.hasMK=false;
	%client.Downed=false;
	%client.PerksHUD="";
	%client.PerksCount=0;
	%client.Reviving=false;
	%client.ReviveTarget="";
	%client.ReviveSchedule="";
	%client.Grenades=0;
	%client.hasMonkeyBomb=false;
	%client.MonkeyBombs=0;
	
	if(%mini.NZStage == 1){
		%client.setDead(1);
		%client.setLives(0);
		if(isObject(%client.player)) %client.player.delete();
        %client.spectateInit(%this);
		messageClient(%client,"","<color:ffffff>You will spawn once the round is over.");
	}
	
}

//Gameover function
function Slayer_NZ_preRoundEnd(%mini,%winner,%nameList){
	%mini.play2dAll("NZ_Gameover_" @ strReplace(strUpr(%mini.NZ_GameoverMusic)," ","_"));
	for(%i=0;%i<%mini.numMembers;%i++)
		messageClient(%mini.member[%i],'',"<color:ffffff>Gameover, you survived " @ %mini.Round @ " round(s).");
}


//Change stage function
function Slayer_NZ_ChangeStage(%mini,%stage){
	%mini.NZStage = %stage;
}

//A tick for our MVM logics.
function Slayer_NZ_Tick(%mini){
	
	//Stage guide:
	//-1 (Round end)
	//0 (Round start)
	//1 (Gameplay)
	
	if(%mini.NZStage == 1){
		%hellHound=false;
		if(%mini.Round/%mini.HellHoundRound == (%mini.Round/%mini.HellHoundRound << 0) && %mini.NZ_HellHounds){
			%hellHound=true;
		}
		
		//Hell hounds will spawn every 0.25s no matter what. (Make it chaotic as hell.)
		//Zombies on the other hand will spawn every 1.5 seconds on Round 1, and this progressively increases to 0.5s by round 11.
		%delay = 250; //Assume it is hellhounds.
		if(!%hellHound){
			//Okay it's not, let do the more complicated maths, this makes it so by round 11 it is max spawnrate.
			%delay = 1500 - 100 * mClampF(%mini.Round - 1,0.0,10.0);
		}
		
		//Do zombie spawning.
		%zombieCount=%mini.NaziZombies.getCount();
		if(%mini.ZombieCount){
			%simTime = getSimTime();
			if(%simTime - %mini.NZLastSpawn >= %delay){
				if(%hellHound){
					if(%zombieCount < (%mini.NZ_HellHoundAmount * %mini.numMembers)){
						%mini.ZombieCount--;
						preCreateHellHound(%mini);
						%mini.NZLastSpawn = %simTime;
					}
				}else{
					if(%zombieCount < %mini.NZ_MaxZombies){
						%mini.ZombieCount--;
						CreateNaziZombie(%mini);
						%mini.NZLastSpawn = %simTime;
					}
				}
			}
		}else if(!%zombieCount){
			%mini.NZStage=-1;
		}
	}else{
		if(%mini.NZStage==-1){
			//Do end round sequence.
			
			//Play sound
			%sound=NZ_RoundEndSound;
			if(%mini.Round/%mini.HellHoundRound == (%mini.Round/%mini.HellHoundRound << 0) && %mini.NZ_HellHounds){
				%sound=NZ_HellHoundEndSound;
			}
			
			//Reset clients that have DIED...
			if(%mini.lives){
				for(%i=0;%i<%mini.numMembers;%i++){
					%cl=%mini.member[%i];
					if(!%cl.getLives() && !isObject(%cl.player)){
						%cl.setLives(%mini.lives);
						%cl.setDead(0);
						%cl.instantRespawn();
						//%cl.score=%mini.NZ_StartingScore;
					}
				}
			}
			
			//Increase round.
			%mini.Round++;
			%mini.play2dAll(%sound);
			
			%mini.NZStage = -0.5;
			%mini.NZStageChange = schedule(8000,0,"Slayer_NZ_ChangeStage",%mini,0);
			
		}else if(%mini.NZStage==0){
			//Do start round sequence
			%mini.ZombieCount=(%mini.NZ_StartAmount+(%mini.NZ_AmountInc*(%mini.Round-1)));
			
			//Play sound
			%sound=NZ_RoundStartSound;
			if(%mini.Round/%mini.HellHoundRound == (%mini.Round/%mini.HellHoundRound << 0) && %mini.NZ_HellHounds){
				%sound=NZ_HellHoundStartSound;
				//Also do fetch me their souls.
				schedule(8000,0,NZ_HellHoundVoice,%mini);
				//Modify the zombiecount.
				%mini.ZombieCount=mFloor(%mini.ZombieCount/2); //Same as normal zombies, but halve the amount.
			}
			
			//Play the round starting sound effect to everyone.
			for(%i=0;%i<%mini.numMembers;%i++){
				%mini.member[%i].Grenades+=2;
				if(%mini.member[%i].Grenades > 4)
					%mini.member[%i].Grenades=4;
			}
			%mini.play2dAll(%sound);
			
			%mini.NZStage = 0.5;
			%mini.NZStageChange = schedule(8000,0,"Slayer_NZ_ChangeStage",%mini,1);
			
		}
	}
	
	if(%mini.NZ_DoublePoints)
		%mini.NZ_DoublePoints--;
	
	if(%mini.NZ_InstaKill)
		%mini.NZ_InstaKill--;
	
	if(%mini.NZ_FireSale > 0){
		%mini.NZ_FireSale--;
		if(%mini.NZ_FireSale <= 0){
			//Time to remove all duplicates.
			for(%i=%mini.NZ_MysteryTotal-1;%i>-1;%i--){
				%box=%mini.NZ_BoxLocations.getObject(%i);
				if(%box.MysteryBox != %mini.MysteryBox){
					if(isObject(%MysteryBox=%box.MysteryBox)){
						%MysteryBox.light.delete();
						%MysteryBox.weapon.delete();
						%MysteryBox.lid.delete();
						%MysteryBox.delete();
						
						%teddy=new StaticShape(){
							datablock=TeddyBearShape;
							scale="0.1 0.1 0.1";
						};
						MissionCleanup.add(%teddy);
						%teddy.setTransform(%box.getTransform());
						%box.teddy=%teddy;
						%box.MysteryBox="";
					}
				}
			}
		}
	}
	
	for(%i=%mini.NZ_TotalPowerups-1;%i>-1;%i--){
		%powerup=%mini.NZ_Powerups.getObject(%i);
		if(getSimTime() >= %powerup.Lifetime+30000){
			%mini.NZ_Powerups.remove(%powerup);
			%mini.NZ_TotalPowerups--;
			%powerup.emitterNode.delete();
			%powerup.delete();
		}
	}
	
	//Have they got the music? Or dont bother if there isn't any teddy bears.
	if(!isObject(%mini.NZ_EasterEggAudioEmitter) && %mini.NZ_TotalTeddyBears){
		%allFound=true;
		for(%i=0;%i<%mini.NZ_TotalTeddyBears;%i++){
			if(%mini.NZ_TeddyBears.getObject(%i).isEnabled){
				%allFound=false;
				break;
			}
		}
		if(%allFound){
			NZ_PlayEasterEgg(%mini);
			%mini.NZ_TeddyBears.getObject(0).NZ_onEEComplete();
		}
	}
	
	//Do all the HUD nonsense here, oh and buying stuff?
	if(%mini.numMembers){
		for(%i=0;%i<%mini.numMembers;%i++){
			%cl=%mini.member[%i];
			if(!isObject(%player=%cl.player))
				continue; //Skip if they dont have a player object. assuming dead.
			
			%print="<font:Arial Bold:40>\c0";
			if(%mini.Round < 11){
				%print=%print @ "<bitmap:Add-Ons/GM_NZ/r" @ %mini.Round @ ">";
			}else{
				%print=%print @ %mini.Round;
			}
			
			//Grenades?
			if(%cl.hasMonkeyBomb && %cl.MonkeyBombs)
				%print=%print SPC "\c6" @ %cl.MonkeyBombs @ "x<bitmap:Add-Ons/GM_NZ/m>";
			else if(!%cl.hasMonkeyBomb && %cl.Grenades)
				%print=%print SPC "\c6" @ %cl.Grenades @ "x<bitmap:Add-Ons/GM_NZ/g>";
			
			%print=%print SPC %cl.PerksHUD;
			
			//Power ups?
			if(%mini.NZ_InstaKill || %mini.NZ_DoublePoints || %mini.NZ_FireSale){
				%print=%print @ " ";
				if(%mini.NZ_DoublePoints)
					%print=%print @ "<bitmap:Add-Ons/GM_NZ/d>";
				if(%mini.NZ_InstaKill)
					%print=%print @ "<bitmap:Add-Ons/GM_NZ/i>";
				if(%mini.NZ_FireSale)
					%print=%print @ "<bitmap:Add-Ons/GM_NZ/f>";
			}
			
			%print=%print @ "<just:right>\c3" @ %cl.score;
			bottomPrint(%cl,%print,0.3);
			
			//We need to see if this player is holding down interact key.
			%isInteracting = (%player.interact && (getSimTime() - %player.lastInteract) >= 250);
			
			//Barricade
			%playerPos=%player.getPosition();
			for(%b=0;%b<%mini.NZ_TotalBarricades;%b++){
				%barricade=%mini.NZ_Barricades.getObject(%b);
				if(NZ_Distance(%playerPos,%barricade.getPosition()) <= 4){
					%plankCount=0;
					for(%p=0;%p<5;%p++){
						if(isObject(%barricade.planks[%p])){
							%plankCount++;
						}
					}
					if(%plankCount < 5){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet key to repair",0.3);
						if(%isInteracting && !%barricade.repairing){
							%barricade.repairBarricade(%cl); //We are argumenting client, so speed cola effect can be applied.
						}
					}
					break;
				} 
			}
			
			%maxTools = %player.getDatablock().maxWeapons; //Just so I don't re-execute this alot.
			//Item store.
			for(%b=0;%b<%mini.NZ_TotalStores;%b++){
				%store=%mini.NZ_Stores.getObject(%b);
				if(NZ_Distance(%playerPos,%store.getPosition()) <= 4){
					
					%slot="";
					%hasItem=false;
					for(%p=0;%p<%maxTools;%p++){		
						if(%slotItem=%player.tool[%p]){
							if(%slotItem == %store.itemStore || %slotItem == %store.itemStore.NZ_Upgrade.getId()){
								%hasItem=%slotItem;
								break;
							}
						}else if(%slot $= ""){
							%slot=%p;
						}
					}
					
					if(!%hasItem && %slot !$= ""){
						%msg = "<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet key to buy<br>" @ %store.itemStore.uiName @ " [Cost: " @ %store.cost @ "]";
						if(%isInteracting && %cl.score >= %store.cost){
							%cl.score-=%store.cost;
							%player.weaponCount++;
							%player.tool[%slot]=%store.itemStore;
							messageClient(%cl,'MsgItemPickup','',%slot,%store.itemStore);
							//Play the weapon buying sound.
							%cl.play2d(NZ_WeaponBuySound);
						}
					}else if(%hasItem){
						if(%hasItem.NZ_Upgrade !$= ""){
							%cost=%store.cost * 0.5;
							%msg = "<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet key to buy<br>" @ %store.itemStore.uiName @ "<br>Ammo [Cost: " @ %cost @ "]";
						}else{
							%cost=4500;
							%msg = "<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet key to buy<br>" @ %store.itemStore.uiName @ "<br>Upgraded Ammo [Cost: " @ %cost @ "]";
						}
						
						if(%isInteracting && %cl.score >= %cost)
							if(NZ_GrantAmmo(%player,%hasItem))
								%cl.score-=%cost;
					}
					
					centerPrint(%cl,%msg,0.3);
					break;
				}
			}
			
			
			if(%mini.NZ_FireSale <= 0){
				if(%mini.MysteryBox && %mini.MysteryBox.count >= 0){
					if(%mini.MysteryBox.ready){
						if(NZ_Distance(%playerPos,%mini.MysteryBox.getPosition()) <= 3){
							centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to open<br>[Cost: 950]",0.3);
							if(%cl.score >= 950 && %isInteracting){
								//OPEN!
								%cl.score-=950;
								%mini.MysteryBox.ready=false; //Make it false so people cant buy again.
								%mini.MysteryBox.buyer=%cl; //Prevent other idiots from stealing.
								//Play open and randomize animation.
								NZ_MysteryBoxOpen(%mini.MysteryBox); //Argument the box.
							}
						}
					}else if(%cl == %mini.MysteryBox.buyer && %mini.MysteryBox.weaponReady){
						if(NZ_Distance(%playerPos,%mini.MysteryBox.getPosition()) <= 3){
							centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to trade",0.3);
							if(%isInteracting){
								
								//Handle
								%close=false;
								if(isObject(%mini.MysteryBox.weapon)){
									%item=%mini.MysteryBox.weapon.getDatablock();
									if(%item != NZ_MonkeyBombItem.getId()){
										%slot="";
										%hasItem=false;
										for(%p=0;%p<%maxTools;%p++){
											%slotItem=%player.tool[%p];
											if(!%slotItem && %slot $= ""){
												%slot=%p;
											}
											if(%slotItem==%item){
												%hasItem=true;
												break;
											}
										}
										if(!%hasItem && %slot !$= ""){
											%player.weaponCount++;
											%player.tool[%slot]=%item;
											messageClient(%cl,'MsgItemPickup','',%slot,%item);
											%close=true;
											
											//Just so they don't get scammed by having the weapon before.
											//Let grant them ammo for the weapon. (%bool is there cuz the function returns a bool... ignore it)
											%bool = NZ_GrantAmmo(%player,%item);
											
										}
									}else{
										%close=%cl.hasMonkeyBomb=true;
										%cl.MonkeyBombs=3;
									}
								}else{
									%close=true;
								}
								
								if(%close){
									if(isEventPending(%mini.MysteryBox.close)){
										cancel(%mini.MysteryBox.close);
									}
									NZ_MysteryBoxClose(%mini.MysteryBox); //Close.
								}
							}
						}
					}
				}
			}else{
				for(%b=%mini.NZ_MysteryTotal-1;%b>-1;%b--){
					%box=%mini.NZ_BoxLocations.getObject(%b);
					if(isObject(%MysteryBox=%box.MysteryBox)){
						if(%MysteryBox.ready){
							if(NZ_Distance(%playerPos,%MysteryBox.getPosition()) <= 3){
								centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to open<br>[Cost: 10]",0.3);
								if(%cl.score >= 10 && %isInteracting){
									//OPEN!
									%cl.score-=10;
									%MysteryBox.ready=false; //Make it false so people cant buy again.
									%MysteryBox.buyer=%cl; //Prevent other idiots from stealing.
									//Play open and randomize animation.
									NZ_MysteryBoxOpen(%MysteryBox); //Argument the box.
								}
								break;
							}
						}else if(%cl == %MysteryBox.buyer && %MysteryBox.weaponReady){
							if(NZ_Distance(%playerPos,%MysteryBox.getPosition()) <= 3){
								centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to trade",0.3);
								if(%isInteracting){
									
									//Handle
									%close=false;
									if(isObject(%MysteryBox.weapon)){
										%item=%MysteryBox.weapon.getDatablock();
										if(%item != NZ_MonkeyBombItem.getId()){
											%slot="";
											%hasItem=false;
											for(%p=0;%p<%maxTools;%p++){
												%slotItem=%player.tool[%p];
												if(!%slotItem && %slot $= ""){
													%slot=%p;
												}
												if(%slotItem==%item){
													%hasItem=true;
													break;
												}
											}
											if(!%hasItem && %slot !$= ""){
												%player.weaponCount++;
												%player.tool[%slot]=%item;
												messageClient(%cl,'MsgItemPickup','',%slot,%item);
												%close=true;
												
												//Just so they don't get scammed by having the weapon before.
												//Let grant them ammo for the weapon. (%bool is there cuz the function returns a bool... ignore it)
												%bool = NZ_GrantAmmo(%player,%item);
												
											}
										}else{
											%close=%cl.hasMonkeyBomb=true;
											%cl.MonkeyBombs=3;
										}
									}else{
										%close=true;
									}
									
									if(%close){
										if(isEventPending(%MysteryBox.close)){
											cancel(%MysteryBox.close);
										}
										NZ_MysteryBoxClose(%MysteryBox); //Close.
									}
								}
								break;
							}
						}
					}
				}
			}
			
			//Perk-a-cola, only do their logics. if the shop exist, and client doesnt have the perk yet.
			//At this point, player position can just be eyepoint.
			%playerPos=%player.getEyePoint();
			if(%cl.PerksCount < %mini.NZ_PerksLimit && !%player.getMountedImage(0).isPerkBottle && !%cl.Downed){
				if(%mini.NZ_JuggernogShop !$= "" && !%cl.hasJG){
					if(NZ_Distance(%playerPos,%mini.NZ_JuggernogShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Juggernog [Cost: 2500]",0.3);
						if(%isInteracting && %cl.score >= 2500){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottleJGImage,0);
						}
					}
				}if(%mini.NZ_DoubletapShop !$= "" && !%cl.hasDT){
					if(NZ_Distance(%playerPos,%mini.NZ_DoubletapShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Double Tap [Cost: 2000]",0.3);
						if(%isInteracting && %cl.score >= 2000){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottleDTImage,0);
						}
					}
				}if(%mini.NZ_SpeedcolaShop !$= "" && !%cl.hasSC){
					if(NZ_Distance(%playerPos,%mini.NZ_SpeedcolaShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Speed Cola [Cost: 3000]",0.3);
						if(%isInteracting && %cl.score >= 3000){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottleSCImage,0);
						}
					}
				}if(%mini.NZ_QuickreviveShop !$= "" && !%cl.hasQR){
					if(NZ_Distance(%playerPos,%mini.NZ_QuickreviveShop.getPosition()) <= 4){
						if(%mini.numMembers > 1)
							%price=1500;
						else
							%price=500;
						
						if(%mini.numMembers > 1 || %mini.NZ_SoloQR){
							centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Quick Revive [Cost: " @ %price @ "]",0.3);
							if(%isInteracting && %cl.score >= %price){
								//Unmount their knife...
								%player.unmountImage(0);
								//Mount them the bottle!
								%player.mountImage(PerkBottleQRImage,0);
							}
						}
					}
				}if(%mini.NZ_MulekickShop !$= "" && !%cl.hasMK){
					if(NZ_Distance(%playerPos,%mini.NZ_MulekickShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Mule Kick [Cost: 4000]",0.3);
						if(%isInteracting && %cl.score >= 4000){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottleMKImage,0);
						}
					}
				}if(%mini.NZ_DeadshotShop !$= "" && !%cl.hasDS){
					if(NZ_Distance(%playerPos,%mini.NZ_DeadshotShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Deadshot Daiquiri [Cost: 1500]",0.3);
						if(%isInteracting && %cl.score >= 1500){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottleDSImage,0);
						}
					}
				}if(%mini.NZ_PHDFlopperShop !$= "" && !%cl.hasPHD){
					if(NZ_Distance(%playerPos,%mini.NZ_PHDFlopperShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>PHD Flopper [Cost: 2000]",0.3);
						if(%isInteracting && %cl.score >= 2000){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottlePHDImage,0);
						}
					}
				}if(%mini.NZ_StaminUpShop !$= "" && !%cl.hasSU){
					if(NZ_Distance(%playerPos,%mini.NZ_StaminUpShop.getPosition()) <= 4){
						centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Stamin' Up [Cost: 2000]",0.3);
						if(%isInteracting && %cl.score >= 2000){
							//Unmount their knife...
							%player.unmountImage(0);
							//Mount them the bottle!
							%player.mountImage(PerkBottleSUImage,0);
						}
					}
				}
			}
			if(%mini.NZ_PackAPunchShop !$= ""){
				if(NZ_Distance(%playerPos,%mini.NZ_PackAPunchShop.getPosition()) <= 4){
					centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to Pack-A-Punch<br>[Cost: 5000]",0.3);
					if(%isInteracting && isObject(%image=%player.getMountedImage(0))){
						//Only do shit if they holding weapon.
						//Validate whether it can be upgraded?
						%upgrade=%image.item.NZ_Upgrade;
						
						if(isObject(%upgrade) && %cl.score >= 5000){
							%cl.score-=5000;
							%player.tool[%player.currTool]=%upgrade.getId();
							messageClient(%cl,'MsgItemPickup','',%player.currTool,%upgrade.getId());
							
						}
					}
				}
			}
			if(%mini.NZ_BowieKnifeShop !$= "" && !%cl.hasBowieKnife){
				if(NZ_Distance(%playerPos,%mini.NZ_BowieKnifeShop.getPosition()) <= 4){
					centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to buy<br>Bowie Knife [Cost: 3000]",0.3);
					if(%isInteracting && %cl.score >= 3000){
						%cl.hasBowieKnife=true;
						%cl.score-=3000;
					}
				}
			}
			
			
			//Door logic.
			if(%mini.NZ_TotalDoors){
				for(%d=0;%d<%mini.NZ_TotalDoors;%d++){
					%door=%mini.NZ_Doors.getObject(%d);
					if(%door.isEnabled){
						if(NZ_Distance(%door.getPosition(),%playerPos) <= 4){
							centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to open<br>[Cost: " @ %door.cost @ "]",0.3);
							if(%isInteracting && %cl.score >= %door.cost){
								%cl.score-=%door.cost;
								%door.isEnabled=false;
								//Process.
								%door.NZ_onDoorBought(%cl);
							}
						}
					}
				}
			}
			
			//Revive logic.
			if(!%cl.Downed){
				if(!isObject(%cl.ReviveTarget)){
					%raycast=firstWord(containerRaycast(%playerPos,vectorAdd(%playerPos,vectorScale(%player.getEyeVector(),2)),$TypeMasks::PlayerObjectType,%player));
					if(isObject(%raycast)){
						if(%raycast.getClassName() $= "Player" && %raycast.client.Downed && !%raycast.client.Reviving){
							if(!%isInteracting){
								centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Hold jet to revive",0.3);
							}else{
								%raycast.client.Reviving=true;
								%cl.ReviveTarget=%raycast;
								%delay=3000;
								if(%cl.hasQR){
									%delay=1500;
								}
								%cl.ReviveSchedule=%raycast.schedule(%delay,"NZ_Revive");
							}
						}
					}
				}
			}
			
			if(isObject(%cl.ReviveTarget)){
				%target=%cl.ReviveTarget;
				%reviving=true;
				
				if(!isObject(%target) || %target.getState() $= "Dead"){
					%reviving=false;
				}else if(!isObject(%player) || %player.getState() $= "Dead" || %cl.Downed){
					%reviving=false;
				}else if(!%isInteracting || firstWord(containerRaycast(%playerPos,vectorAdd(%playerPos,vectorScale(%player.getEyeVector(),2)),$TypeMasks::PlayerObjectType,%player)) != %target || NZ_Distance(%player.getPosition(),%target.getPosition()) > 4){
					%reviving=false;
				}
				
				if(%reviving){
					centerPrint(%cl,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Reviving " @ %target.client.name,0.3);
					centerPrint(%target.client,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>" @ %cl.name @ " is reviving you...",0.3);
				}else{
					%cl.ReviveTarget.client.Reviving=false;
					%cl.ReviveTarget="";
					if(isEventPending(%cl.ReviveSchedule)){
						cancel(%cl.ReviveSchedule);
						%cl.ReviveSchedule="";
					}
				}
			}
			
			//Power ups
			for(%b=0;%b<%mini.NZ_TotalPowerups;%b++){
				%powerup=%mini.NZ_Powerups.getObject(%b);
				if(NZ_Distance(%playerPos,%powerup.getPosition()) <= 4){
					//First remove the object before picking up.
					NZ_PickupPowerup(%powerup,%mini);
					break;
				}
			}
		}
		
		if(%mini.NZ_DebugMode){
			if(isObject(%player=%mini.member[0].player) && %player.getState() !$= "Dead"){
				if(%node=NZ_GetNearestNode(%player.getPosition())){
					if(%node.group != %mini.NZ_PreviousChunk){
						DebugChunk(%mini,%node.group);
					}
				}
			}
		}
		
	}
	
	%mini.NZTick=schedule(34,0,Slayer_NZ_Tick,%mini);
	
}
