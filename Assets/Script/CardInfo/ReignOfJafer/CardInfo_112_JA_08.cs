using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_112_JA_08 : CardInfo
{
    public CardInfo_112_JA_08()
    {
        this.cardNo = "112_JA_08";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ジョック";
        this.cardName2 = "世話焼きおじさん";
        this.power = 3;
        this.toughness = 4;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.RaquelVillanueva;
        this.classList = new List<EnumController.Class>() { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.LadyAndTheTramp;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【おじさん物語】このキャラクターをプレイしたとき、あなたの場に他のキャラクターが３体以上いるなら、ロアを２つ得る。";
    }
}
