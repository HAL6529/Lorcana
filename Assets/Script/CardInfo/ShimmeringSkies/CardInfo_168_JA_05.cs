using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_168_JA_05 : CardInfo
{
    public CardInfo_168_JA_05()
    {
        this.cardNo = "168_JA_05";
        this.inkCost = 4;
        this.availableInk = false;
        this.cardName1 = "サファイアのクロミコン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.DustinPanzino;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ShimmeringSkies;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【パワー充填】このアイテムはエグザートで場に出る。\r\n 【サファイアの光】(エグザード)，２(インク)，あなたのアイテム１つを退場させる ： ロアを２つ得る。";
    }
}
