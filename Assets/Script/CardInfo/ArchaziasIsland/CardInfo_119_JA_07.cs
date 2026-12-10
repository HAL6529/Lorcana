using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_119_JA_07 : CardInfo
{
    public CardInfo_119_JA_07()
    {
        this.cardNo = "119_JA_07";
        this.inkCost = 3;
        this.availableInk = false;
        this.cardName1 = "インクガイザー";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.KevinSidharta;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald, EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.Lorcana;
        this.type = EnumController.Type.Action;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "各プレイヤーは自分のインクウェルにあるすべてのカードをエグザートする。その後自分のインクウェルにあるカードが３枚より多い各プレイヤーは、自分のインクウェルからそこにあるカードが３枚になるまでランダムなカードを手札に戻す。";
    }
}
