using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_094_JA_09 : CardInfo
{
    public CardInfo_094_JA_09()
    {
        this.cardNo = "094_JA_09";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "STAND OUT";
        this.cardName2 = "スタンド・アウト";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RaquelVillanueva;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.Fabled_vol1;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Song;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "（コスト３以上のキャラクターは(エグザード)することでこの歌をコストを支払わずに歌える。）\r\n キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、+３(攻撃力)され、回避を得る。（回避を持つキャラクターには回避を持つキャラクターだけがチャレンジできる。）";
    }
}
