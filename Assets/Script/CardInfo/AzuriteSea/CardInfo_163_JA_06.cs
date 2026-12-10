using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_163_JA_06 : CardInfo
{
    public CardInfo_163_JA_06()
    {
        this.cardNo = "163_JA_06";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "アズライト航海記";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.ValerioBuonfantino;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Common;
        this.cardText = "このターン、あなたは追加で手札を１枚インクウェルに裏向きで置いてもよい。カードを１枚引く。（追加でインクウェルに置くカードもインクウェル・シンボルを見せる。）";
    }
}
