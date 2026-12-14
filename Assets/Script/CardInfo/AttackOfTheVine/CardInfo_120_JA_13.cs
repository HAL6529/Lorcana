using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_120_JA_13 : CardInfo
{
    public CardInfo_120_JA_13()
    {
        this.cardNo = "120_JA_13";
        this.inkCost = 7;
        this.availableInk = true;
        this.cardName1 = "ウーおばあちゃん";
        this.cardName2 = "モーレツ・レッサーパンダ";
        this.power = 5;
        this.toughness = 7;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.MaliaEwart;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Mentor, EnumController.Class.RedPanda };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.TemporaryShift4 };
        this.expansion = EnumController.Expansion.AttackOfTheVine;
        this.title = EnumController.Title.TurningRed;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "かりそめ変身４（４(インク)を支払うことであなたの《ウーおばあちゃん》の上にこのカードをプレイしてもよい。あなたのターン終了時、このキャラクターからすべてのダメージを取り除き、このカードのみを手札に戻す。）\r\n 【烈磋般打拳】このキャラクターが他のキャラクター１体にチャレンジするたび、ロアを２つ得て、各対戦相手はロアを２つ失う。";
    }
}
