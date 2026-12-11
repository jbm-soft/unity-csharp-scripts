using CatGateBreakers.Core;
using CatGateBreakers.Data;
using CatGateBreakers.Monetization;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace CatGateBreakers.UI
{
    public class LobbyController : MonoBehaviour
    {
        [Header("Top Currencies & Power")]
        [SerializeField] private TextMeshProUGUI coinsText;
        [SerializeField] private TextMeshProUGUI gemsText;
        [SerializeField] private TextMeshProUGUI powerText;
        [SerializeField] private Button soundToggleButton;
        [SerializeField] private TextMeshProUGUI soundToggleLabel;

        [Header("Home Elements & Stage Selector")]
        [SerializeField] private TextMeshProUGUI chapterTitleText;
        [SerializeField] private Button prevStageButton;
        [SerializeField] private Button nextStageButton;
        [SerializeField] private TextMeshProUGUI stageButtonLabel;
        [SerializeField] private TextMeshProUGUI offlineGoldLabel;
        [SerializeField] private GameObject toastBoxObject;
        [SerializeField] private TextMeshProUGUI toastNoticeLabel;

        [Header("Panels")]
        [SerializeField] private GameObject homePanel;
        [SerializeField] private GameObject squadPanel;
        [SerializeField] private GameObject researchPanel;
        [SerializeField] private GameObject codexPanel;
        [SerializeField] private GameObject shopPanel;

        [Header("Gear 3-Merge Showcase (Inside Research/Gear Tab)")]
        [SerializeField] private Image[] gearSlotFrames;
        [SerializeField] private Image[] gearSlotIcons;
        [SerializeField] private TextMeshProUGUI[] gearSlotLabels;
        [SerializeField] private Button mergeAllGearButton;
        [SerializeField] private Button drawGearChestButton;
        [SerializeField] private Sprite commonFrameSprite;
        [SerializeField] private Sprite rareFrameSprite;
        [SerializeField] private Sprite epicFrameSprite;
        [SerializeField] private Sprite legendFrameSprite;

        [Header("Dynamic Containers & Templates")]
        [SerializeField] private Transform squadGridContainer;
        [SerializeField] private GameObject catCardTemplate;
        [SerializeField] private Transform researchListContainer;
        [SerializeField] private Transform codexListContainer;
        [SerializeField] private Transform shopPassListContainer;
        [SerializeField] private GameObject richRowTemplate;

        [Header("Buttons")]
        [SerializeField] private Button playCampaignButton;
        [SerializeField] private Button playInfiniteButton;
        [SerializeField] private Button playDailyButton;
        [SerializeField] private Button playBossRaidButton;
        [SerializeField] private Button claimOfflineButton;
        [SerializeField] private Button drawRelicButton;
        [SerializeField] private Button claimFreeDailyGemsButton;
        [SerializeField] private Button buyNoAdsButton;

        [Header("Bottom Nav Tabs & Red Notification Dots")]
        [SerializeField] private Button[] navButtons;
        [SerializeField] private Image[] navBackgrounds;
        [SerializeField] private GameObject[] navRedDots;
        [SerializeField] private Sprite activeTabSprite;
        [SerializeField] private Sprite inactiveTabSprite;

        private float _toastTimer;
        private int _browsingStage = 1;

        private void Start()
        {
            if (GameManager.Instance == null)
            {
                var gmGo = new GameObject("GameManager");
                gmGo.AddComponent<GameManager>();
                gmGo.AddComponent<AdManager>();
            }

            if (AudioManager.Instance != null) AudioManager.Instance.PlayLobbyBgm();
            _browsingStage = Mathf.Max(1, GameManager.Instance.Data.currentStage);

            GameManager.Instance.OnCurrencyChanged += RefreshHeaderAndDots;
            GameManager.Instance.OnDataUpdated += RefreshAll;

            if (soundToggleButton != null)
            {
                soundToggleButton.onClick.AddListener(() =>
                {
                    GameManager.Instance.ToggleSound();
                    RefreshAll();
                });
            }

            if (prevStageButton != null)
            {
                prevStageButton.onClick.AddListener(() =>
                {
                    if (_browsingStage > 1)
                    {
                        _browsingStage--;
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                        RefreshAll();
                    }
                });
            }

            if (nextStageButton != null)
            {
                nextStageButton.onClick.AddListener(() =>
                {
                    int maxUnlocked = Mathf.Max(1, GameManager.Instance.Data.currentStage);
                    if (_browsingStage < maxUnlocked)
                    {
                        _browsingStage++;
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
                        RefreshAll();
                    }
                    else
                    {
                        ShowToast($"STAGE {maxUnlocked} 클리어 시 다음 지역이 개방됩니다!");
                    }
                });
            }

            if (playCampaignButton != null)
                playCampaignButton.onClick.AddListener(() => GameManager.Instance.StartGame(GameModeType.Campaign, _browsingStage));
            if (playInfiniteButton != null)
                playInfiniteButton.onClick.AddListener(() => GameManager.Instance.StartGame(GameModeType.Infinite));
            if (playDailyButton != null)
                playDailyButton.onClick.AddListener(() => GameManager.Instance.StartGame(GameModeType.DailyChallenge));
            if (playBossRaidButton != null)
                playBossRaidButton.onClick.AddListener(() => GameManager.Instance.StartGame(GameModeType.BossRaid));

            if (claimOfflineButton != null)
            {
                claimOfflineButton.onClick.AddListener(() =>
                {
                    long claimed = GameManager.Instance.ClaimOfflineReward();
                    ShowToast(claimed > 0 ? $"참치캔 공장 수익 +{claimed:N0}G 획득!" : "아직 생산된 골드가 없습니다!");
                    RefreshAll();
                });
            }

            if (mergeAllGearButton != null)
            {
                mergeAllGearButton.onClick.AddListener(() =>
                {
                    int merged = GameManager.Instance.MergeAllGear();
                    if (merged > 0)
                    {
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayBlueGate();
                        ShowToast($"일괄 3합성 성공! 상위 등급 장비 {merged}개 진화!");
                        BuildResearchAndGear();
                        RefreshHeaderAndDots();
                    }
                    else
                    {
                        ShowToast("동일 등급 장비 3개가 모이면 진화할 수 있습니다!");
                    }
                });
            }

            if (drawGearChestButton != null)
            {
                drawGearChestButton.onClick.AddListener(() =>
                {
                    if (GameManager.Instance.SpendGems(30))
                    {
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayBlueGate();
                        var item = GameManager.Instance.AddRandomGearDrop(1, 4);
                        ShowToast($"장비 획득! [{GameManager.GetRarityNameKo(item.rarity)}] {GameManager.GetSlotNameKo(item.slot)}");
                        BuildResearchAndGear();
                        RefreshHeaderAndDots();
                    }
                    else
                    {
                        ShowToast("다이아가 부족합니다! (30 다이아 필요)");
                    }
                });
            }

            if (drawRelicButton != null)
            {
                drawRelicButton.onClick.AddListener(() =>
                {
                    if (GameManager.Instance.SpendGems(40))
                    {
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayBlueGate();
                        var relic = GameManager.Instance.DrawRandomRelic();
                        int lvl = GameManager.Instance.GetRelicLevel(relic.id);
                        ShowToast($"유물 획득! [{relic.nameKo} Lv.{lvl}]");
                        BuildResearchAndGear();
                        RefreshHeaderAndDots();
                    }
                    else
                    {
                        ShowToast("다이아가 부족합니다! (40 다이아 필요)");
                    }
                });
            }

            if (claimFreeDailyGemsButton != null)
            {
                claimFreeDailyGemsButton.onClick.AddListener(() =>
                {
                    if (GameManager.Instance.ClaimDailyFreeGems())
                        ShowToast("일일 보급품 +40 다이아 & +500G & 장비 1개 획득!");
                    else
                        ShowToast("오늘의 무료 보급품은 이미 수령했습니다!");
                    RefreshAll();
                    BuildShopPassList();
                });
            }

            if (buyNoAdsButton != null)
            {
                buyNoAdsButton.onClick.AddListener(() =>
                {
                    AdManager.Instance.PurchaseNoAdsPack(() =>
                    {
                        ShowToast("VIP 광고 제거 활성화! +300 다이아 지급!");
                        RefreshAll();
                    });
                });
            }

            if (navButtons != null && navButtons.Length >= 5)
            {
                navButtons[0].onClick.AddListener(() => SelectTab(0, homePanel));
                navButtons[1].onClick.AddListener(() => { SelectTab(1, squadPanel); BuildSquadGrid(); });
                navButtons[2].onClick.AddListener(() => { SelectTab(2, researchPanel); BuildResearchAndGear(); });
                navButtons[3].onClick.AddListener(() => { SelectTab(3, codexPanel); BuildCodexAndMissions(); });
                navButtons[4].onClick.AddListener(() => { SelectTab(4, shopPanel); BuildShopPassList(); });
            }

            if (toastBoxObject != null) toastBoxObject.SetActive(false);
            SelectTab(0, homePanel);
            RefreshAll();
        }

        private void Update()
        {
            if (_toastTimer > 0f)
            {
                _toastTimer -= Time.unscaledDeltaTime;
                if (_toastTimer <= 0f && toastBoxObject != null)
                    toastBoxObject.SetActive(false);
            }
        }

        private void OnDestroy()
        {
            if (GameManager.Instance != null)
            {
                GameManager.Instance.OnCurrencyChanged -= RefreshHeaderAndDots;
                GameManager.Instance.OnDataUpdated -= RefreshAll;
            }
        }

        private void ShowToast(string msg)
        {
            if (toastNoticeLabel == null || toastBoxObject == null) return;
            toastNoticeLabel.text = msg;
            toastBoxObject.SetActive(true);
            _toastTimer = 2.3f;
        }

        private void SelectTab(int index, GameObject targetPanel)
        {
            if (AudioManager.Instance != null) AudioManager.Instance.PlayClick();
            if (homePanel != null) homePanel.SetActive(targetPanel == homePanel);
            if (squadPanel != null) squadPanel.SetActive(targetPanel == squadPanel);
            if (researchPanel != null) researchPanel.SetActive(targetPanel == researchPanel);
            if (codexPanel != null) codexPanel.SetActive(targetPanel == codexPanel);
            if (shopPanel != null) shopPanel.SetActive(targetPanel == shopPanel);

            if (navBackgrounds != null)
            {
                for (int i = 0; i < navBackgrounds.Length; i++)
                {
                    if (navBackgrounds[i] != null && activeTabSprite != null && inactiveTabSprite != null)
                        navBackgrounds[i].sprite = (i == index) ? activeTabSprite : inactiveTabSprite;
                }
            }
        }

        private void RefreshAll()
        {
            RefreshHeaderAndDots();
            var gm = GameManager.Instance;
            int maxStage = Mathf.Max(1, gm.Data.currentStage);
            _browsingStage = Mathf.Clamp(_browsingStage, 1, maxStage);
            var biome = GameCatalog.GetBiome(_browsingStage);

            if (chapterTitleText != null)
                chapterTitleText.text = $"{biome.chapterNameKo}  ·  STAGE {_browsingStage}";

            if (stageButtonLabel != null)
                stageButtonLabel.text = $"STAGE {_browsingStage} 출격!";

            if (offlineGoldLabel != null)
            {
                long offline = gm.CalculateOfflineReward();
                offlineGoldLabel.text = offline > 0 ? $"참치공장 +{offline:N0}G" : "참치공장";
            }

            if (soundToggleLabel != null)
                soundToggleLabel.text = gm.Data.soundEnabled ? "BGM ON" : "BGM OFF";
        }

        private void RefreshHeaderAndDots()
        {
            var gm = GameManager.Instance;
            if (coinsText != null) coinsText.text = $"{gm.Data.coins:N0}";
            if (gemsText != null) gemsText.text = $"{gm.Data.gems:N0}";
            if (powerText != null) powerText.text = $"전투력 {gm.CalculateCombatPower():N0}";

            if (navRedDots != null && navRedDots.Length >= 5)
            {
                if (navRedDots[0] != null) navRedDots[0].SetActive(gm.CalculateOfflineReward() >= 100);
                if (navRedDots[1] != null) navRedDots[1].SetActive(gm.CanAffordSquadUpgrade());
                if (navRedDots[2] != null) navRedDots[2].SetActive(gm.CanMergeAnyGear());
                if (navRedDots[3] != null) navRedDots[3].SetActive(gm.HasUnclaimedMission());
                if (navRedDots[4] != null) navRedDots[4].SetActive(gm.CanClaimDailyFreeGems() || gm.HasUnclaimedPassReward());
            }
        }

        private void BuildShopPassList()
        {
            if (shopPassListContainer == null || richRowTemplate == null) return;
            foreach (Transform child in shopPassListContainer) Destroy(child.gameObject);

            var gm = GameManager.Instance;
            foreach (var p in GameCatalog.PassMilestones)
            {
                bool claimed = gm.Data.claimedPassIds.Contains(p.id);
                bool ready = gm.Data.highestStageCleared >= p.requiredStage && !claimed;

                var row = Instantiate(richRowTemplate, shopPassListContainer);
                row.SetActive(true);
                SetRowContent(
                    row,
                    Resources.Load<Sprite>("Art/UI/gacha_chest"),
                    p.titleKo,
                    $"STAGE {p.requiredStage} 정복 보상: +{p.rewardGems}다이아, +{p.rewardCoins:N0}G, [{GameManager.GetRarityNameKo(p.minGearRarity)}+] 장비",
                    claimed ? "수령완료" : (ready ? "패스수령!" : $"ST.{p.requiredStage}"),
                    ready,
                    () =>
                    {
                        gm.Data.claimedPassIds.Add(p.id);
                        gm.AddGems(p.rewardGems);
                        gm.AddCoins(p.rewardCoins);
                        var g = gm.AddRandomGearDrop(p.minGearRarity, Mathf.Min(5, p.minGearRarity + 1));
                        gm.Save();
                        if (AudioManager.Instance != null) AudioManager.Instance.PlayBlueGate();
                        ShowToast($"패스 수령! +{p.rewardGems}다이아 & [{GameManager.GetRarityNameKo(g.rarity)}] {GameManager.GetSlotNameKo(g.slot)}!");
                        BuildShopPassList();
                        RefreshHeaderAndDots();
                    });
            }
        }

        private void BuildSquadGrid()
        {
            if (squadGridContainer == null || catCardTemplate == null) return;
            foreach (Transform child in squadGridContainer) Destroy(child.gameObject);

            var gm = GameManager.Instance;
            foreach (var cat in GameCatalog.CatClasses)
            {
                var entry = gm.GetCatEntry(cat.id);
                var cardGo = Instantiate(catCardTemplate, squadGridContainer);
                cardGo.SetActive(true);

                var portrait = cardGo.transform.Find("Portrait")?.GetComponent<Image>();
                var nameTxt = cardGo.transform.Find("NameTxt")?.GetComponent<TextMeshProUGUI>();
                var subTxt = cardGo.transform.Find("SubTxt")?.GetComponent<TextMeshProUGUI>();
                var actBtn = cardGo.transform.Find("ActionBtn")?.GetComponent<Button>();
                var actLbl = cardGo.transform.Find("ActionBtn/Label")?.GetComponent<TextMeshProUGUI>();

                if (portrait != null)
                {
                    portrait.sprite = Resources.Load<Sprite>(cat.spriteResourcePath);
                    portrait.color = (entry != null && entry.unlocked) ? Color.white : new Color(0.25f, 0.28f, 0.35f, 1f);
                }

                int slotIdx = gm.Data.equippedCatIds.IndexOf(cat.id);
                if (entry != null && entry.unlocked)
                {
                    string slotTag = slotIdx == 0 ? "[주력] " : (slotIdx == 1 ? "[지원] " : "");
                    if (nameTxt != null) nameTxt.text = $"{slotTag}{cat.displayNameKo} Lv.{entry.level}";
                    float dmg = cat.baseDamage * (1f + (entry.level - 1) * 0.15f);
                    if (subTxt != null) subTxt.text = $"{cat.roleTagKo} · 공격력 {dmg:F0}";

                    long upgCost = 200L * entry.level;
                    if (actLbl != null)
                        actLbl.text = slotIdx >= 0 ? $"강화 {upgCost:N0}G" : "편성 교체";

                    if (actBtn != null)
                    {
                        actBtn.onClick.AddListener(() =>
                        {
                            if (slotIdx >= 0)
                            {
                                if (gm.SpendCoins(upgCost))
                                {
                                    entry.level++;
                                    gm.Data.totalUpgradesDone++;
                                    gm.Save();
                                    ShowToast($"{cat.displayNameKo} Lv.{entry.level} 달성!");
                                }
                                else ShowToast("골드가 부족합니다!");
                            }
                            else
                            {
                                gm.Data.equippedCatIds.Insert(0, cat.id);
                                if (gm.Data.equippedCatIds.Count > 2)
                                    gm.Data.equippedCatIds.RemoveAt(2);
                                gm.Save();
                                ShowToast($"[{cat.displayNameKo}] 주력 배치 완료! (2종 동시 출전)");
                            }
                            RefreshHeaderAndDots();
                            BuildSquadGrid();
                        });
                    }
                }
                else
                {
                    if (nameTxt != null) nameTxt.text = cat.displayNameKo;
                    if (subTxt != null) subTxt.text = cat.roleTagKo;
                    string costStr = cat.unlockCostGems > 0 ? $"{cat.unlockCostGems} 다이아" : $"{cat.unlockCostCoins:N0} G";
                    if (actLbl != null) actLbl.text = $"해금 {costStr}";

                    if (actBtn != null)
                    {
                        actBtn.onClick.AddListener(() =>
                        {
                            bool paid = cat.unlockCostGems > 0 ? gm.SpendGems(cat.unlockCostGems) : gm.SpendCoins(cat.unlockCostCoins);
                            if (paid && entry != null)
                            {
                                entry.unlocked = true;
                                if (!gm.Data.equippedCatIds.Contains(cat.id))
                                {
                                    if (gm.Data.equippedCatIds.Count < 2)
                                        gm.Data.equippedCatIds.Add(cat.id);
                                    else
                                        gm.Data.equippedCatIds[1] = cat.id;
                                }
                                gm.Save();
                                ShowToast($"신규 대원 [{cat.displayNameKo}] 합류 및 편성!");
                                RefreshHeaderAndDots();
                                BuildSquadGrid();
                            }
                            else ShowToast("재화가 부족합니다!");
                        });
                    }
                }
            }
        }

        private void BuildResearchAndGear()
        {
            var gm = GameManager.Instance;

            GearSlotType[] slots = { GearSlotType.Weapon, GearSlotType.Armor, GearSlotType.Drone };
            for (int i = 0; i < 3; i++)
            {
                int bestR = gm.GetBestGearRarity(slots[i]);
                int totalPieces = 0;
                foreach (var g in gm.Data.gearInventory)
                {
                    if (g.slot == slots[i] && g.rarity == bestR) totalPieces = g.count;
                }

                if (gearSlotIcons != null && i < gearSlotIcons.Length && gearSlotIcons[i] != null)
                {
                    gearSlotIcons[i].sprite = Resources.Load<Sprite>(GameManager.GetSlotSpritePath(slots[i]));
                }
                if (gearSlotFrames != null && i < gearSlotFrames.Length && gearSlotFrames[i] != null)
                {
                    gearSlotFrames[i].sprite = bestR switch
                    {
                        >= 5 => legendFrameSprite,
                        4 => epicFrameSprite,
                        3 => rareFrameSprite,
                        _ => commonFrameSprite
                    };
                }
                if (gearSlotLabels != null && i < gearSlotLabels.Length && gearSlotLabels[i] != null)
                {
                    gearSlotLabels[i].text = bestR > 0
                        ? $"[{GameManager.GetRarityNameKo(bestR)}]\n보유 {totalPieces}/3"
                        : "미장착";
                }
            }

            if (researchListContainer == null || richRowTemplate == null) return;
            foreach (Transform child in researchListContainer) Destroy(child.gameObject);

            foreach (var rel in GameCatalog.Relics)
            {
                int rLvl = gm.GetRelicLevel(rel.id);
                if (rLvl <= 0) continue;
                var row = Instantiate(richRowTemplate, researchListContainer);
                row.SetActive(true);
                SetRowContent(row, Resources.Load<Sprite>("Art/UI/gacha_chest"),
                    $"[유물] {rel.nameKo} Lv.{rLvl}", rel.bonusDescKo, "장착중", false, null);
            }

            foreach (var res in GameCatalog.ResearchUpgrades)
            {
                int lvl = gm.GetResearchLevel(res.id);
                long cost = GameCatalog.GetResearchCost(res, lvl);
                var row = Instantiate(richRowTemplate, researchListContainer);
                row.SetActive(true);

                bool maxed = lvl >= res.maxLevel;
                SetRowContent(
                    row,
                    Resources.Load<Sprite>("Art/Icons/icon_lab"),
                    $"{res.titleKo}  (Lv.{lvl}/{res.maxLevel})",
                    res.descKo,
                    maxed ? "MAX" : $"{cost:N0} G",
                    !maxed,
                    () =>
                    {
                        if (gm.SpendCoins(cost))
                        {
                            gm.IncrementResearch(res.id);
                            BuildResearchAndGear();
                        }
                        else ShowToast("골드가 부족합니다!");
                    });
            }
        }

        private void BuildCodexAndMissions()
        {
            if (codexListContainer == null || richRowTemplate == null) return;
            foreach (Transform child in codexListContainer) Destroy(child.gameObject);

            var gm = GameManager.Instance;

            foreach (var e in GameCatalog.EnemyCodex)
            {
                bool found = gm.Data.discoveredEnemyIds.Contains(e.id);
                var row = Instantiate(richRowTemplate, codexListContainer);
                row.SetActive(true);
                var spr = Resources.Load<Sprite>(e.spriteResourcePath);
                SetRowContent(
                    row,
                    spr,
                    found ? $"[도감] {e.nameKo}" : "[미발견 적군] ???",
                    found ? e.descKo : "전장에서 처치 시 도감 등록 (+10 다이아)",
                    found ? "확인됨" : "미발견",
                    false,
                    null,
                    found ? Color.white : new Color(0.1f, 0.12f, 0.18f, 1f));
            }

            foreach (var m in GameCatalog.Missions)
            {
                bool claimed = gm.Data.claimedMissionIds.Contains(m.id);
                int prog = m.statType switch
                {
                    "kills" => gm.Data.totalKills,
                    "gates" => gm.Data.totalGatesPassed,
                    "bosses" => gm.Data.totalBossesKilled,
                    "upgrades" => gm.Data.totalUpgradesDone,
                    "stage" => gm.Data.highestStageCleared,
                    _ => 0
                };
                bool ready = prog >= m.targetCount && !claimed;

                var row = Instantiate(richRowTemplate, codexListContainer);
                row.SetActive(true);
                SetRowContent(
                    row,
                    Resources.Load<Sprite>("Art/Icons/icon_gem"),
                    m.titleKo,
                    $"진행: {Mathf.Min(prog, m.targetCount)}/{m.targetCount}  (+{m.rewardGems}다이아, +{m.rewardCoins}G)",
                    claimed ? "완료" : (ready ? "수령!" : "진행중"),
                    ready,
                    () =>
                    {
                        gm.Data.claimedMissionIds.Add(m.id);
                        gm.AddGems(m.rewardGems);
                        gm.AddCoins(m.rewardCoins);
                        ShowToast($"업적 달성! +{m.rewardGems} 다이아 & +{m.rewardCoins}G!");
                        BuildCodexAndMissions();
                        RefreshHeaderAndDots();
                    });
            }
        }

        private void SetRowContent(
            GameObject row,
            Sprite icon,
            string title,
            string subtitle,
            string btnText,
            bool interactable,
            UnityEngine.Events.UnityAction onClick,
            Color? iconTint = null)
        {
            var iconImg = row.transform.Find("Icon")?.GetComponent<Image>();
            var titleTxt = row.transform.Find("TitleTxt")?.GetComponent<TextMeshProUGUI>();
            var subTxt = row.transform.Find("SubTxt")?.GetComponent<TextMeshProUGUI>();
            var actBtn = row.transform.Find("ActionBtn")?.GetComponent<Button>();
            var actLbl = row.transform.Find("ActionBtn/Label")?.GetComponent<TextMeshProUGUI>();

            if (iconImg != null)
            {
                iconImg.sprite = icon;
                iconImg.color = iconTint ?? Color.white;
            }
            if (titleTxt != null) titleTxt.text = title;
            if (subTxt != null) subTxt.text = subtitle;
            if (actLbl != null) actLbl.text = btnText;
            if (actBtn != null)
            {
                actBtn.interactable = interactable;
                actBtn.onClick.RemoveAllListeners();
                if (onClick != null) actBtn.onClick.AddListener(onClick);
            }
        }
    }
}
