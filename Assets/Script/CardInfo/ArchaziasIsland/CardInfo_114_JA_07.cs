using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_114_JA_07 : CardInfo
{
    public CardInfo_114_JA_07()
    {
        this.cardNo = "114_JA_07";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ピート";
        this.cardName2 = "宇宙海賊";
        this.power = 5;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.KennethAnderson;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Villain, EnumController.Class.Pirate };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald, EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身４（４(インク)を支払うことであなたの《ピート》の上にこのカードをプレイしてもよい。）\r\n 【恐るべき計略】このキャラクターがエグザートしている間、対戦相手のキャラクターは歌を歌うために(エグザード)できず、あなたの海賊・キャラクターは耐久 +１を得る。（耐久 +１を持つキャラクターに与えられるダメージは１減る。）";
    }
}
