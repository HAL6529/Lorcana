using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_018_JA_13 : CardInfo
{
    public CardInfo_018_JA_13()
    {
        this.cardNo = "018_JA_13";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "マイク・ワゾウスキ";
        this.cardName2 = "トップを目指すヒーロー";
        this.power = 0;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.EvaWidermann;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Hero, EnumController.Class.Monster };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.MonstersInc;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "【友だち見っけ！】このキャラクターをプレイしたとき、またはこれがクエストするたび、各プレイヤーは自分のデッキの一番上のカードを公開する。それがキャラクター・カードなら、そのプレイヤーは手札に加えてもよい。公開したカードが手札に加えられていないなら、そのプレイヤーはデッキの一番下に置く。";
    }
}
