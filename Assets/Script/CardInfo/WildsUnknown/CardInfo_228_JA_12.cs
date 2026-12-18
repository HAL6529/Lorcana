using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_228_JA_12 : CardInfo
{
    public CardInfo_228_JA_12()
    {
        this.cardNo = "228_JA_12";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "ダンブロッホ王家のタペストリー";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.NatalieDombois;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Brave;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【切り裂かれた絆】このアイテムはエグザートで場に出る。\r\n 【絆を繕う】(エグザード)，このアイテムを退場させる：各プレイヤーは自分の捨て札にあるすべてのキャラクター・カードをデッキに加えてシャッフルする。";
    }
}
