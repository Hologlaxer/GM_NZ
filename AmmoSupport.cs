//This function will grant ammo to weapons depending on what ammo system is supported.
//At the moment only gravity cat, and two individual weapons: Raygun and Wunderwaffe.

function NZ_GrantAmmo(%player,%item){
	
	//We got an item, let see what weapon pack.
	if((%ammotype = %item.gc_ammotype) !$= ""){
		//It is a gravity cat weapon, let set max ammo then.
		if(%player.toolAmmo[%ammotype] >= $GCAmmoList::MaxAmmo[%ammotype])
			return false; //They already maxed out.
		%player.toolAmmo[%ammotype] = $GCAmmoList::MaxAmmo[%ammotype]; //They haven't maxed out yet, let give them ammo.
		return true; //Successful.
	}
	
	//Raygun and Porter X2
	if(%item == RaygunItem.getId()){
		if(%player.client.SideColdCells >= 160)
			return false;
		%player.client.SideColdCells=160;
		return true;
	}
	
	if(%item == PorterX2Item.getId()){
		if(%player.client.SideColdCellsX2 >= 200)
			return false;
		%player.client.SideColdCellsX2=200;
		return true;
	}
	
	//My wunderwaffe DG-2 and JZ
	if(%item == WunderwaffeDG2Item.getId()){
		if(%player.client.WWDG2SideAmmo >= 15)
			return false;
		%player.client.WWDG2SideAmmo=15;
		return true;
	}
	
	if(%item == WunderwaffeDG2JZItem.getId()){
		if(%player.client.WWDG2JZSideAmmo >= 30)
			return false;
		%player.client.WWDG2JZSideAmmo=30;
		return true;
	}
	
	//Winter howl and fury
	if(%item == WinterHowlItem.getId()){
		if(%player.client.WHSideAmmo >= 24)
			return false;
		%player.client.WHSideAmmo=24;
		return true;
	}
	
	if(%item == WinterFuryItem.getId()){
		if(%player.client.WHFurySideAmmo >= 36)
			return false;
		%player.client.WHFurySideAmmo=36;
		return true;
	}

	return false; //Failed to find supported weapon.
}
