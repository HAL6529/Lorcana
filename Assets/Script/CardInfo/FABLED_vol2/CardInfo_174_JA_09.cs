using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_174_JA_09 : CardInfo
{
    public CardInfo_174_JA_09()
    {
        this.cardNo = "174_JA_09";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "リロ";
        this.cardName2 = "さいこうにすごい探検家";
        this.power = 2;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MarianaMoreno;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Steel };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.Fabled_vol2;
        this.title = EnumController.Title.LiloAndStitch;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【みんな、行動開始よ！】このキャラクターをプレイしたとき、あなたの他のキャラクター全員はこのターン、果敢+２を得る。（果敢+２を持つキャラクターはチャレンジしている間、+２(攻撃力)される。）\r\n 【やっつけちゃえ！】このキャラクターがクエストするたび、エイリアン・キャラクター１体を選び、そのキャラクターはこのターン、果敢 +２と「このキャラクターはレディしているキャラクターにチャレンジできる。」を得る。";
    }
}
