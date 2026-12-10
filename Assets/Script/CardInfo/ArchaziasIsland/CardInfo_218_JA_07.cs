using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_218_JA_07 : CardInfo
{
    public CardInfo_218_JA_07()
    {
        this.cardNo = "218_JA_07";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "悪魔の目のダイヤ";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.IsabellaCeravolo;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.TheRescuers;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【パワーの対価】(エグザード)：このターンにあなたのキャラクターがダメージを受けていたなら、ロアを１つ得る。";
    }
}
