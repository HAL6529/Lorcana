using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_131_JA_08 : CardInfo
{
    public CardInfo_131_JA_08()
    {
        this.cardNo = "131_JA_08";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "クリキー";
        this.cardName2 = "部隊の一員";
        this.power = 4;
        this.toughness = 3;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.YuNguyen;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Ally };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【嬢在戦場】あなたの場にエグザートしている他のキャラクターが２体以上いる間、このキャラクターは+２(ロア値)される。";
    }
}
