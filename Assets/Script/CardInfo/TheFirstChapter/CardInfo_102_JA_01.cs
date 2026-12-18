using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_102_JA_01 : CardInfo
{
    public CardInfo_102_JA_01()
    {
        this.cardNo = "102_JA_01";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "失敬したシミター";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KendallHale;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.Aladdin;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【真剣】(エグザード)：キャラクター１体を選び、このターン、+１(攻撃力)する。《アラジン》という名前のキャラクターが選ばれたなら、代わりに+２(攻撃力)する。";
    }
}
