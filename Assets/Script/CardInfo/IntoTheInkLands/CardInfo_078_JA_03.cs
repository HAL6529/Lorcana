using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_078_JA_03 : CardInfo
{
    public CardInfo_078_JA_03()
    {
        this.cardNo = "078_JA_03";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "ライル・ティベリウス・ローク";
        this.cardName2 = "狡猾な雇われ兵";
        this.power = 2;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MikeParker;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【もうわかったろ？】このキャラクターをプレイしたとき、対戦相手のキャラクター１体を選び、そのキャラクターはそれのプレイヤーの次のターンの間、暴勇を得る。（暴勇を持つキャラクターはクエストできず、可能ならチャレンジする。）\r\n 【偉いぞ、よく志願した】あなたの他のキャラクター１体が退場するたび、各対戦相手はロアを１つ失う。";
    }
}
