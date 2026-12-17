# XamDataGrid 列の Row、Column、RowSpan、ColumnSpan の考え方

XamDataGrid で、フィールドの配置を `Row`、`Column`、`RowSpan`、`ColumnSpan` で指定するサンプルです。
`FieldGroup` を使うときは、その配下の `Field` も含めて 1 つの領域とみなして、これらの値を設定します。サンプルには、`FieldGroup` を含む 3 通りのレイアウト (レイアウト①から③) を並べています。

詳しい解説は、KB 記事「[XamDataGrid 列の Row、Column、RowSpan、ColumnSpan の考え方](https://kb.jp.infragistics.com/?p=2865)」を参照してください。

## ポイント

- [MainWindow.xaml](KB2865_XamDataGrid_FieldPositioning/MainWindow.xaml): レイアウトごとに XamDataGrid を置き、`AutoArrangeCells="Never"` を指定して、`Field` と `FieldGroup` の `Row`、`Column`、`RowSpan`、`ColumnSpan` を明示しています。

## 実行方法

Visual Studio でソリューション `KB2865_XamDataGrid_FieldPositioning.sln` を開いて実行してください。
ターゲットフレームワークは .NET Framework 4.8 で、Infragistics WPF 19.2 のアセンブリ (`InfragisticsWPF4.*`) を参照します。作成時点の版のまま保存してあるため、実行には Infragistics WPF 19.2 のインストールが必要です。

## ライセンス

このリポジトリは Unlicense で公開されています。詳細は [LICENSE](LICENSE) を参照してください。
