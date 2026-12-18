using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_110_JA_09 : CardInfo
{
    public CardInfo_110_JA_09()
    {
        this.cardNo = "110_JA_09";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "パワーライン";
        this.cardName2 = "ワールド・グレート・ロックスター";
        this.power = 6;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.NicholasKole;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4, EnumController.KeywordAvility.Singer9 };
        this.expansion = EnumController.Expansion.Fabled_vol1;
        this.title = EnumController.Title.MickeyMouse;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身４（４(インク)を支払うことであなたの《パワーライン》の上にこのカードをプレイしてもよい。）\r\n 歌声９（このキャラクターは歌を歌う際にコスト９として扱う。）\r\n 【マッシュアップ】あなたの各ターンに一度、このキャラクターが歌を歌うたび、あなたのデッキの上からカードを４枚見る。コスト９以下の歌・カードを１枚公開しコストを支払わずにプレイしてもよい。残りを好きな順番でデッキの一番下に置く。";
    }
}
