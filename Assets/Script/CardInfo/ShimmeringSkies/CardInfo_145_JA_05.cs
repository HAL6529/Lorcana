using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_145_JA_05 : CardInfo
{
    public CardInfo_145_JA_05()
    {
        this.cardNo = "145_JA_05";
        this.inkCost = 9;
        this.availableInk = false;
        this.cardName1 = "ノッティンガムのシェリフ";
        this.cardName2 = "尻のでかい欲張り";
        this.power = 5;
        this.toughness = 9;
        this.lore = 4;
        this.illustrator = EnumController.Illustrator.JosepSole;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Villain };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Support };
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.RobinHood;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【足しにはなるんでな】このキャラクターをプレイするコストの支払いはあなたの場のアイテムと同じ数だけ１(インク)減る。\r\n 支援（このキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、これの(攻撃力)をそれの(攻撃力)に加えてもよい。）";
    }
}
