using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_134_JA_01 : CardInfo
{
    public CardInfo_134_JA_01()
    {
        this.cardNo = "134_JA_01";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "毒リンゴ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.AndrewTrabbold;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.TheFirstChapter;
        this.title = EnumController.Title.SnowWhiteAndTheSevenDwarfs;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ひとくちお食べ…】１(インク)，このアイテムを退場させる：キャラクター１体を選び、エグザートする。プリンセス・キャラクターが選ばれたなら、代わりに退場させる。";
    }
}
