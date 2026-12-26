
#if UNITY_EDITOR
using UnityEditor; using UnityEngine; using UnityEngine.UI; using UnityEditor.SceneManagement; using TMPro; using UnityEngine.EventSystems;
public class KDHPrettyGenerator{
 [MenuItem("KDH/Generate (Pretty)")] public static void Generate(){
  System.IO.Directory.CreateDirectory("Assets/Scenes"); System.IO.Directory.CreateDirectory("Assets/Prefabs");
  CreateBootScene(); CreateNameEntryScene(); CreateLobbyScene(); CreateChatScene(); CreateEndingScene();
  AssetDatabase.SaveAssets(); AssetDatabase.Refresh(); EditorSceneManager.OpenScene("Assets/Scenes/Boot.unity"); }
 static Camera CreateCamera(){ var camGO=new GameObject("Main Camera", typeof(Camera), typeof(AudioListener)); var cam=camGO.GetComponent<Camera>();
  cam.clearFlags=CameraClearFlags.SolidColor; cam.backgroundColor=new Color(0.06f,0.07f,0.1f,1f); cam.orthographic=true; camGO.tag="MainCamera"; return cam; }
 static Canvas CreateCanvas(Camera cam){ var canvasGO=new GameObject("Canvas", typeof(Canvas), typeof(CanvasScaler), typeof(GraphicRaycaster));
  var canvas=canvasGO.GetComponent<Canvas>(); canvas.renderMode=RenderMode.ScreenSpaceCamera; canvas.worldCamera=cam;
  var scaler=canvasGO.GetComponent<CanvasScaler>(); scaler.uiScaleMode=CanvasScaler.ScaleMode.ScaleWithScreenSize; scaler.referenceResolution=new Vector2(1080,1920); scaler.matchWidthOrHeight=1f;
  if(Object.FindObjectOfType<EventSystem>()==null){ var es=new GameObject("EventSystem", typeof(EventSystem), typeof(StandaloneInputModule)); }
  var bg=new GameObject("BG", typeof(RectTransform), typeof(Image)); bg.transform.SetParent(canvas.transform,false); bg.GetComponent<Image>().color=new Color(0.08f,0.09f,0.14f,1f); return canvas; }
 static TextMeshProUGUI TMP(string name,string text,int size, TextAlignmentOptions align){ var go=new GameObject(name, typeof(RectTransform), typeof(TextMeshProUGUI));
  var t=go.GetComponent<TextMeshProUGUI>(); t.text=text; t.fontSize=size; t.alignment=align; t.color=Color.white; go.GetComponent<RectTransform>().sizeDelta=new Vector2(900,120); return t; }
 static Button Button(string name,string label, Transform parent, Vector2 pos){ var go=new GameObject(name, typeof(RectTransform), typeof(Image), typeof(Button));
  go.transform.SetParent(parent,false); var rt=go.GetComponent<RectTransform>(); rt.sizeDelta=new Vector2(820,128); rt.anchoredPosition=pos; go.GetComponent<Image>().color=new Color(1,1,1,0.08f);
  var l=TMP("Label", label, 40, TextAlignmentOptions.Center); l.transform.SetParent(go.transform,false); return go.GetComponent<Button>(); }
 static GameObject Card(string name, Transform parent, Vector2 size, Vector2 pos){ var c=new GameObject(name, typeof(RectTransform), typeof(Image)); c.transform.SetParent(parent,false);
  var rt=c.GetComponent<RectTransform>(); rt.sizeDelta=size; rt.anchoredPosition=pos; c.GetComponent<Image>().color=new Color(1,1,1,0.06f); return c; }
 static void CreateBootScene(){ var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam=CreateCamera(); var canvas=CreateCanvas(cam);
  new GameObject("Boot").AddComponent<Boot>(); EditorSceneManager.SaveScene(s,"Assets/Scenes/Boot.unity"); }
 static void CreateNameEntryScene(){ var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam=CreateCamera(); var canvas=CreateCanvas(cam);
  var root=new GameObject("NameEntryUI"); root.transform.SetParent(canvas.transform,false); var title=TMP("Title","kpopdemonhunters Messenger",68,TextAlignmentOptions.Center); title.rectTransform.anchoredPosition=new Vector2(0,760); title.transform.SetParent(root.transform,false);
  var card=Card("Card", root.transform, new Vector2(920,720), new Vector2(0,200));
  var nameLabel=TMP("NameLabel","Enter your name",34,TextAlignmentOptions.Left); nameLabel.rectTransform.anchoredPosition=new Vector2(-360,360); nameLabel.transform.SetParent(card.transform,false);
  var inputGO=new GameObject("InputName", typeof(TMP_InputField), typeof(Image)); inputGO.transform.SetParent(card.transform,false); var ir=inputGO.GetComponent<RectTransform>(); ir.sizeDelta=new Vector2(820,120); ir.anchoredPosition=new Vector2(0,280);
  var ph=TMP("Placeholder","Player",36,TextAlignmentOptions.Left); ph.color=new Color(1,1,1,0.5f); ph.transform.SetParent(inputGO.transform,false); var tx=TMP("Text","",40,TextAlignmentOptions.Left); tx.transform.SetParent(inputGO.transform,false);
  var input=inputGO.GetComponent<TMP_InputField>(); input.textViewport=tx.rectTransform; input.textComponent=tx; input.placeholder=ph;
  var gdLabel=TMP("GenderLabel","Gender",34,TextAlignmentOptions.Left); gdLabel.rectTransform.anchoredPosition=new Vector2(-360,140); gdLabel.transform.SetParent(card.transform,false);
  var ddGO=new GameObject("GenderDropdown", typeof(TMP_Dropdown), typeof(Image)); ddGO.transform.SetParent(card.transform,false); var ddRect=ddGO.GetComponent<RectTransform>(); ddRect.sizeDelta=new Vector2(820,110); ddRect.anchoredPosition=new Vector2(0,60);
  var label=TMP("Label","Male",36,TextAlignmentOptions.Left); label.transform.SetParent(ddGO.transform,false); var dd=ddGO.GetComponent<TMP_Dropdown>(); dd.captionText=label; dd.options.Add(new TMP_Dropdown.OptionData("Male")); dd.options.Add(new TMP_Dropdown.OptionData("Female")); dd.options.Add(new TMP_Dropdown.OptionData("Other"));
  var btn=Button("ContinueBtn","Continue", card.transform, new Vector2(0,-200)); var langBtn=Button("LangBtn","EN / KR", root.transform, new Vector2(0,-760));
  var ctrl=root.AddComponent<NameEntryController>(); ctrl.inputName=input; ctrl.genderDropdown=dd; btn.onClick.AddListener(ctrl.OnContinue); langBtn.onClick.AddListener(ctrl.OnToggleLang);
  EditorSceneManager.SaveScene(s,"Assets/Scenes/NameEntry.unity"); }
 static void CreateLobbyScene(){ var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam=CreateCamera(); var canvas=CreateCanvas(cam); var root=new GameObject("LobbyUI"); root.transform.SetParent(canvas.transform,false);
  var title=TMP("Title","kpopdemonhunters Messenger",64,TextAlignmentOptions.Center); title.rectTransform.anchoredPosition=new Vector2(0,740); title.transform.SetParent(root.transform,false);
  var card=Card("Card", root.transform, new Vector2(920,720), new Vector2(0,140)); var btn=Button("StartEpisode","Start Episode 1", card.transform, new Vector2(0,40)); var langBtn=Button("LangBtn","EN / KR", root.transform, new Vector2(0,-760));
  var bannerAnchor=new GameObject("BannerAnchor", typeof(RectTransform)).GetComponent<RectTransform>(); bannerAnchor.SetParent(root.transform,false); bannerAnchor.anchorMin=new Vector2(0,0); bannerAnchor.anchorMax=new Vector2(1,0); bannerAnchor.pivot=new Vector2(0.5f,0); bannerAnchor.sizeDelta=new Vector2(0,80);
  var ctrl=root.AddComponent<LobbyController>(); ctrl.btnStart=btn; ctrl.title=title; ctrl.bannerAnchor=bannerAnchor; langBtn.onClick.AddListener(ctrl.OnToggleLang);
  EditorSceneManager.SaveScene(s,"Assets/Scenes/Lobby.unity"); }
 static void CreateChatScene(){ var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam=CreateCamera(); var canvas=CreateCanvas(cam);
  var root=new GameObject("ChatUI"); root.transform.SetParent(canvas.transform,false); var header=Card("Header", root.transform, new Vector2(980,160), new Vector2(0,860));
  var title=TMP("RoomTitle","Backstage",44,TextAlignmentOptions.Left); title.rectTransform.anchoredPosition=new Vector2(-380,0); title.transform.SetParent(header.transform,false);
  var langBtn=Button("LangBtn","EN / KR", header.transform, new Vector2(360,0));
  var scrollGO=new GameObject("ScrollView", typeof(ScrollRect), typeof(Image), typeof(Mask)); scrollGO.transform.SetParent(root.transform,false); var sr=scrollGO.GetComponent<ScrollRect>(); scrollGO.GetComponent<Image>().color=new Color(1,1,1,0.04f);
  var scrollRect=scrollGO.GetComponent<RectTransform>(); scrollRect.anchorMin=new Vector2(0,0.15f); scrollRect.anchorMax=new Vector2(1,0.86f); scrollRect.offsetMin=new Vector2(24,24); scrollRect.offsetMax=new Vector2(-24,-24);
  var viewport=new GameObject("Viewport", typeof(RectMask2D), typeof(RectTransform)); viewport.transform.SetParent(scrollGO.transform,false); var vpRect=viewport.GetComponent<RectTransform>(); vpRect.anchorMin=new Vector2(0,0); vpRect.anchorMax=new Vector2(1,1); vpRect.offsetMin=vpRect.offsetMax=Vector2.zero;
  var content=new GameObject("Content", typeof(RectTransform), typeof(VerticalLayoutGroup)); content.transform.SetParent(viewport.transform,false); var contentRect=content.GetComponent<RectTransform>(); contentRect.anchorMin=new Vector2(0,1); contentRect.anchorMax=new Vector2(1,1); contentRect.pivot=new Vector2(0.5f,1);
  var vlg=content.GetComponent<VerticalLayoutGroup>(); vlg.spacing=16; vlg.childControlWidth=true; vlg.childForceExpandHeight=false; sr.viewport=vpRect; sr.content=contentRect;
  // bubbles
  var bubbleLeft=new GameObject("Bubble_Left"); var blrt=bubbleLeft.AddComponent<RectTransform>(); var blimg=bubbleLeft.AddComponent<Image>(); blimg.color=new Color(1,1,1,0.08f);
  var blv=bubbleLeft.AddComponent<VerticalLayoutGroup>(); blv.padding=new RectOffset(24,24,18,18); blv.childControlHeight=true; blv.childControlWidth=true; blv.childForceExpandHeight=false;
  var bln=TMP("Name","Rumi",26, TextAlignmentOptions.Left); bln.color=new Color(1,1,1,0.6f); bln.transform.SetParent(bubbleLeft.transform,false); var blb=TMP("Body","Message",36, TextAlignmentOptions.Left); blb.transform.SetParent(bubbleLeft.transform,false);
  var bubbleLeftPath="Assets/Prefabs/Bubble_Left.prefab"; PrefabUtility.SaveAsPrefabAsset(bubbleLeft, bubbleLeftPath); Object.DestroyImmediate(bubbleLeft);
  var bubbleRight=new GameObject("Bubble_Right"); var brt=bubbleRight.AddComponent<RectTransform>(); var brimg=bubbleRight.AddComponent<Image>(); brimg.color=new Color(0.49f,0.36f,1f,0.25f);
  var brv=bubbleRight.AddComponent<VerticalLayoutGroup>(); brv.padding=new RectOffset(24,24,18,18); brv.childControlHeight=true; brv.childControlWidth=true; brv.childForceExpandHeight=false;
  var brn=TMP("Name","You",26, TextAlignmentOptions.Left); brn.color=new Color(1,1,1,0.6f); brn.transform.SetParent(bubbleRight.transform,false); var brb=TMP("Body","Message",36, TextAlignmentOptions.Left); brb.transform.SetParent(bubbleRight.transform,false);
  var bubbleRightPath="Assets/Prefabs/Bubble_Right.prefab"; PrefabUtility.SaveAsPrefabAsset(bubbleRight, bubbleRightPath); Object.DestroyImmediate(bubbleRight);
  // choice sheet
  var sheet=new GameObject("ChoiceSheet", typeof(RectTransform), typeof(Image)); sheet.GetComponent<Image>().color=new Color(0,0,0,0.35f);
  var panel=new GameObject("Panel", typeof(RectTransform), typeof(Image), typeof(VerticalLayoutGroup)); panel.transform.SetParent(sheet.transform,false);
  var pr=panel.GetComponent<RectTransform>(); pr.anchorMin=new Vector2(0,0); pr.anchorMax=new Vector2(1,0); pr.pivot=new Vector2(0.5f,0); pr.sizeDelta=new Vector2(0,540); panel.GetComponent<Image>().color=new Color(1,1,1,0.08f);
  var btn=new GameObject("ChoiceButton", typeof(RectTransform), typeof(Image), typeof(Button)); btn.transform.SetParent(panel.transform,false); btn.GetComponent<RectTransform>().sizeDelta=new Vector2(0,120); btn.GetComponent<Image>().color=new Color(1,1,1,0.10f);
  var lb=TMP("Label","Choice",38, TextAlignmentOptions.Left); lb.rectTransform.anchoredPosition=new Vector2(-320,0); lb.transform.SetParent(btn.transform,false);
  var tm=TMP("Timer","10",30, TextAlignmentOptions.Right); tm.rectTransform.anchoredPosition=new Vector2(340,0); tm.transform.SetParent(btn.transform,false);
  var sheetPath="Assets/Prefabs/ChoiceSheet.prefab"; PrefabUtility.SaveAsPrefabAsset(sheet, sheetPath); Object.DestroyImmediate(sheet);
  var chat=root.AddComponent<UIChat>(); chat.content=contentRect; chat.scroll=sr; chat.bubbleLeftPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(bubbleLeftPath); chat.bubbleRightPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(bubbleRightPath);
  chat.choiceSheetPrefab=AssetDatabase.LoadAssetAtPath<GameObject>(sheetPath); chat.roomTitle=title; chat.langBtn=langBtn;
  EditorSceneManager.SaveScene(s,"Assets/Scenes/Chat.unity"); }
 static void CreateEndingScene(){ var s=EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single); var cam=CreateCamera(); var canvas=CreateCanvas(cam);
  var root=new GameObject("EndingUI"); root.transform.SetParent(canvas.transform,false); var title=TMP("Title","ENDING",64, TextAlignmentOptions.Center); title.rectTransform.anchoredPosition=new Vector2(0,820); title.transform.SetParent(root.transform,false);
  var card=Card("Card", root.transform, new Vector2(920,720), new Vector2(0,160)); var labelEn=TMP("LabelEN","Masculine Energy (55%)",44, TextAlignmentOptions.Center); labelEn.rectTransform.anchoredPosition=new Vector2(0,200); labelEn.transform.SetParent(card.transform,false);
  var labelKr=TMP("LabelKR","테토남 55%",40, TextAlignmentOptions.Center); labelKr.rectTransform.anchoredPosition=new Vector2(0,140); labelKr.transform.SetParent(card.transform,false);
  var mbti=TMP("MBTI","ENFJ",40, TextAlignmentOptions.Center); mbti.rectTransform.anchoredPosition=new Vector2(0,80); mbti.transform.SetParent(card.transform,false);
  var summary=TMP("Summary","Thanks for playing.",36, TextAlignmentOptions.Center); summary.rectTransform.anchoredPosition=new Vector2(0,20); summary.transform.SetParent(card.transform,false);
  var em=root.AddComponent<EndingManager>(); em.labelEn=labelEn; em.labelKr=labelKr; em.mbti=mbti; em.title=title; em.summary=summary;
  EditorSceneManager.SaveScene(s,"Assets/Scenes/Ending.unity"); }
}
#endif
