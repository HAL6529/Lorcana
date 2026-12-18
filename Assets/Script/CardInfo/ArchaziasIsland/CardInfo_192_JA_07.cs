using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_192_JA_07 : CardInfo
{
    public CardInfo_192_JA_07()
    {
        this.cardNo = "192_JA_07";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "カカモラ";
        this.cardName2 = "海賊仲間だ";
        this.power = 1;
        this.toughness = 6;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JuanDiegoLeon;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Captain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Moana;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【乗りカカった船】あなたの場に他の海賊・キャラクターがいる間、このキャラクターは果敢+３を得る。（果敢+３を持つキャラクターはチャレンジしている間、+３(攻撃力)される。）";
    }
}
