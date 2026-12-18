using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_181_JA_10 : CardInfo
{
    public CardInfo_181_JA_10()
    {
        this.cardNo = "181_JA_10";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ミニーマウス";
        this.cardName2 = "お化け退治屋";
        this.power = 2;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.BriannaGarcia;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【物陰を照らして】このキャラクターをプレイしたとき、探偵・キャラクター１体を選び、そのキャラクターはこのターン、警戒を得る。（警戒を持つキャラクターは回避を持つかのようにチャレンジできる。）";
    }
}
