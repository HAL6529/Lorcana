using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_150_JA_02 : CardInfo
{
    public CardInfo_150_JA_02()
    {
        this.cardNo = "150_JA_02";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "ジェームズ";
        this.cardName2 = "理想の父親";
        this.power = 3;
        this.toughness = 3;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.KevinHong;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Mentor };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.RiseOfTheFloodBorn;
        this.title = EnumController.Title.ThePrincessAndTheFrog;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【本当に大事なものを見失わないで】このキャラクターが退場したとき、このカードをあなたのインクウェルにエグザートかつ裏向きで置いてもよい。";
    }
}
