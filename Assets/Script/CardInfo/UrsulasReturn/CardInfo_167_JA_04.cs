using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_167_JA_04 : CardInfo
{
    public CardInfo_167_JA_04()
    {
        this.cardNo = "167_JA_04";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "偉大なる石像の龍";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.RyanBittner;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.Mulan;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【ねむり】このアイテムはエグザートで場に出る。\r\n 【めざめ】(エグザード)：あなたの捨て札からキャラクター・カード１枚をインクウェルにエグザートかつ裏向きで置く。";
    }
}
