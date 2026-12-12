using System;
using UnityEditor;
using UnityEngine;

namespace DesktopRogue
{
    internal sealed class ContentEditor : EditorWindow
    {
        internal const string Path="Assets/Resources/GameContent.asset";
        static readonly string[] Keys={"Heroes","Items","Charms","Monsters","Regions","ShrinePool","ShopPool","SecretPool"};
        static readonly string[] Tabs={"人物","遗物","法器","敌人","区域","祭坛池","商店池","暗室池"};
        GameContent asset;
        SerializedObject serialized;
        int tab, row;
        Vector2 listScroll, detailScroll;
        string status;
        bool invalid;

        [MenuItem("Ember Hollow/Content Editor")]
        static void Open()
        {
            if(!AssetDatabase.IsValidFolder("Assets/Resources"))
                AssetDatabase.CreateFolder("Assets","Resources");
            if(!AssetDatabase.LoadAssetAtPath<GameContent>(Path))
            {
                if(System.IO.File.Exists(Path)) throw new InvalidOperationException("Cannot load "+Path);
                var content=CreateInstance<GameContent>();
                content.data.Validate();
                AssetDatabase.CreateAsset(content,Path);
                AssetDatabase.SaveAssetIfDirty(content);
            }
            var window=GetWindow<ContentEditor>("烬灯秘窟 · 内容编辑器");
            window.minSize=new Vector2(650,440);
            window.Bind();
            window.Show();
        }

        void OnEnable() { Undo.undoRedoPerformed+=Refresh; Bind(); }
        void OnDisable() { Undo.undoRedoPerformed-=Refresh; }
        void Refresh() { ValidateData(); Repaint(); }
        void Bind()
        {
            asset=AssetDatabase.LoadAssetAtPath<GameContent>(Path);
            if(!asset) return;
            serialized=new SerializedObject(asset);
            ValidateData();
        }

        void ValidateData()
        {
            if(!asset) return;
            try
            {
                asset.data.Validate();
                invalid=false;
                status="校验通过    ·    修改会在下次 Play 时生效";
            }
            catch(InvalidOperationException e) { invalid=true; status=e.Message; }
        }

        static string Label(string key) => key switch
        {
            "Id"=>"固定编号", "Bombs"=>"初始震爆", "Name"=>"名称", "Trait"=>"特性说明",
            "Hp"=>"基础生命", "Speed"=>"基础移速", "Damage"=>"单发伤害", "Color"=>"主题色",
            "Delay"=>"射击间隔（秒）", "Active"=>"初始法器", "Description"=>"效果描述",
            "Quality"=>"品质（0–3）", "Weight"=>"权重（1–1000）", "Power"=>"效果数值", "Growth"=>"每章增加生命", "SpeedGrowth"=>"每章增加移速",
            "Keeper"=>"守卫名称", "Feature"=>"地形提示", "Tile"=>"地板", "Stone"=>"岩石",
            "Moss"=>"植被", "Accent"=>"强调色", "Layout"=>"布局编号", "Ground"=>"地形",
            "Enemies"=>"普通敌人池", _=>key
        };

        static void Choice(SerializedProperty p,string label,string[] choices)
        {
            int index=EditorGUILayout.Popup(label,p.intValue,choices);
            if(index!=p.intValue) p.intValue=index;
        }

        void Pool(SerializedProperty table,string title,string[] names,int min,bool monsters=false)
        {
            EditorGUILayout.LabelField(title,EditorStyles.boldLabel);
            int remove=-1;
            for(int i=0;i<table.arraySize;i++)
            using(new EditorGUILayout.HorizontalScope())
            {
                var entry=table.GetArrayElementAtIndex(i);
                if(monsters)
                {
                    int keeper=(int)Monster.Keeper;
                    int row=EditorGUILayout.Popup("位置 "+(i+1),entry.intValue>keeper?entry.intValue-1:entry.intValue,names);
                    if(row>=0) entry.intValue=row>=keeper?row+1:row;
                }
                else Choice(entry,"位置 "+(i+1),names);
                using(new EditorGUI.DisabledScope(table.arraySize<=min))
                    if(GUILayout.Button("移除",GUILayout.Width(52))) remove=i;
            }
            if(remove>=0) table.DeleteArrayElementAtIndex(remove);
            if(table.arraySize<names.Length && GUILayout.Button("添加条目"))
            {
                for(int id=0;id<names.Length+(monsters?1:0);id++)
                {
                    if(monsters && id==(int)Monster.Keeper) continue;
                    bool used=false;
                    for(int i=0;i<table.arraySize;i++)
                        if(table.GetArrayElementAtIndex(i).intValue==id) used=true;
                    if(used) continue;
                    int last=table.arraySize++;
                    table.GetArrayElementAtIndex(last).intValue=id;
                    break;
                }
            }
        }

        void Field(SerializedProperty p)
        {
            if(p.name=="Enemies")
            {
                Pool(p,Label(p.name),Array.ConvertAll(Array.FindAll(asset.data.Monsters,m=>m.Id!=(int)Monster.Keeper),m=>m.Name),1,true);
                return;
            }
            if(p.name=="Active")
            {
                Choice(p,Label(p.name),Array.ConvertAll(asset.data.Charms,c=>c.Name));
                return;
            }
            if(p.name=="Ground")
            {
                Choice(p,Label(p.name),new[]{"苔藓","晶簇","浅水","熔火","石棺","荆棘","暗流","光柱","深渊"});
                return;
            }
            if(p.propertyType==SerializedPropertyType.Integer &&
                (p.name=="Color" || p.name=="Tile" || p.name=="Stone" || p.name=="Moss" || p.name=="Accent"))
            {
                int v=p.intValue;
                Color32 c=new Color32((byte)(v>>16),(byte)(v>>8),(byte)v,255);
                EditorGUI.BeginChangeCheck();
                Color32 next=EditorGUILayout.ColorField(new GUIContent(Label(p.name),p.name),c,true,false,false);
                if(EditorGUI.EndChangeCheck()) p.intValue=(next.r<<16)|(next.g<<8)|next.b;
            }
            else using(new EditorGUI.DisabledScope(p.name=="Id"))
                EditorGUILayout.PropertyField(p,new GUIContent(Label(p.name),p.name),true);
        }

        void OnGUI()
        {
            if(!asset || serialized==null) Bind();
            if(!asset) { EditorGUILayout.HelpBox("请重新打开 Content Editor 创建配置。",MessageType.Warning); return; }
            using(new EditorGUILayout.HorizontalScope(EditorStyles.toolbar))
            {
                GUILayout.Label("EMBER HOLLOW   /   v0.9",EditorStyles.boldLabel);
                GUILayout.FlexibleSpace();
                if(GUILayout.Button("定位资源",EditorStyles.toolbarButton)) EditorGUIUtility.PingObject(asset);
                if(GUILayout.Button("校验",EditorStyles.toolbarButton)) ValidateData();
                using(new EditorGUI.DisabledScope(EditorApplication.isPlaying || invalid))
                if(GUILayout.Button("保存配置",EditorStyles.toolbarButton))
                {
                    ValidateData();
                    if(!invalid) { AssetDatabase.SaveAssetIfDirty(asset); status="已保存  ·  "+Path; }
                }
            }
            EditorGUILayout.Space(8);
            int next=GUILayout.Toolbar(tab,Tabs,GUILayout.Height(26));
            if(next!=tab) { tab=next; row=0; listScroll=detailScroll=Vector2.zero; GUI.FocusControl(null); }
            serialized.Update();
            var table=serialized.FindProperty("data").FindPropertyRelative(Keys[tab]);
            using(new EditorGUI.DisabledScope(EditorApplication.isPlaying))
            using(new EditorGUILayout.HorizontalScope())
            {
                if(tab<5 && table.arraySize>0)
                {
                    listScroll=EditorGUILayout.BeginScrollView(listScroll,GUILayout.Width(172));
                    row=Math.Min(row,table.arraySize-1);
                    for(int i=0;i<table.arraySize;i++)
                    {
                        string name=table.GetArrayElementAtIndex(i).FindPropertyRelative("Name").stringValue;
                        if(GUILayout.Toggle(row==i,i.ToString("00")+"    "+name,"Button",GUILayout.Height(26)) && i!=row)
                        { row=i; detailScroll=Vector2.zero; GUI.FocusControl(null); }
                    }
                    EditorGUILayout.EndScrollView();
                    detailScroll=EditorGUILayout.BeginScrollView(detailScroll);
                    var entry=table.GetArrayElementAtIndex(row);
                    EditorGUILayout.LabelField(Tabs[tab]+"   /   "+entry.FindPropertyRelative("Name").stringValue,EditorStyles.boldLabel);
                    if(tab==1 || tab==2)
                        EditorGUILayout.HelpBox("描述中的 {n} 会自动替换为效果数值。",MessageType.Info);
                    if(tab==3) EditorGUILayout.HelpBox("第一章已计入一次增量。图腾固定不动。",MessageType.Info);
                    if(tab==4) EditorGUILayout.HelpBox("布局编号对应 0–8 号模板。守卫不进入普通敌人池。",MessageType.Info);
                    var it=entry.Copy();
                    var end=entry.GetEndProperty();
                    if(it.NextVisible(true))
                        while(!SerializedProperty.EqualContents(it,end))
                        {
                            Field(it);
                            if(!it.NextVisible(false)) break;
                        }
                    if(!invalid && (tab==1 || tab==2))
                    {
                        var item=(tab==1 ? asset.data.Items : asset.data.Charms)[row];
                        EditorGUILayout.Space(10);
                        EditorGUILayout.LabelField("游戏内预览",EditorStyles.boldLabel);
                        EditorGUILayout.HelpBox(item.Grade+"    ·    "+item.Name+"    ·    "+item.Effect+"    ·    抽取权重 "+item.DrawWeight,MessageType.None);
                    }
                    EditorGUILayout.EndScrollView();
                }
                else
                {
                    detailScroll=EditorGUILayout.BeginScrollView(detailScroll);
                    if(tab>=5)
                        Pool(table,Tabs[tab],Array.ConvertAll(asset.data.Items,i=>i.Name),tab==5?2:1);
                    else EditorGUILayout.HelpBox("请恢复缺失的数据表。",MessageType.Error);
                    EditorGUILayout.EndScrollView();
                }
            }
            if(serialized.ApplyModifiedProperties()) ValidateData();
            EditorGUILayout.HelpBox(status,invalid?MessageType.Error:MessageType.Info);
        }
    }
}
