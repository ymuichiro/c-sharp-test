# Hello World API Server (.NET Core with JWT Authentication)

JWT認証機能を持つ.NET Core Web API サーバーです。PostgreSQL 17 対応の設定も含まれています。

## プロジェクト構成

```
HelloWorldApi/
├── Controllers/
│   ├── HelloController.cs     # Hello World APIエンドポイント
│   └── AuthController.cs      # JWT トークン生成（ダミー）
├── Data/
│   └── ApplicationDbContext.cs # Entity Framework DBコンテキスト
├── Program.cs                  # アプリケーション設定とスタートアップ
├── appsettings.json           # 設定ファイル（DB接続文字列含む）
└── HelloWorldApi.http         # API テスト用HTTPファイル
```

## セットアップ手順

### 1. 依存関係のインストール

プロジェクトには以下のNuGetパッケージが含まれています：

- `Microsoft.AspNetCore.Authentication.JwtBearer` - JWT認証
- `Npgsql.EntityFrameworkCore.PostgreSQL` - PostgreSQL接続

### 2. PostgreSQL設定

`appsettings.json` の接続文字列を確認してください：

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Host=localhost;Port=5432;Database=apidb;Username=postgres;Password=postgres"
  }
}
```

### 3. サーバー起動

```bash
dotnet run
```

サーバーは `http://localhost:5198` で起動します。

## API エンドポイント

### 1. 認証なしエンドポイント

#### Hello World (Public)
```
GET /api/hello/public
```

レスポンス例：
```json
{
  "message": "Hello World (Public)!",
  "timestamp": "2025-09-20T14:44:00.000Z"
}
```

#### ダミーJWTトークン生成
```
POST /api/auth/dummy-token
```

レスポンス例：
```json
{
  "token": "eyJhbGciOiJIUzI1NiIsInR5cCI6IkpXVCJ9...",
  "expires": "2025-09-20T15:44:00.000Z",
  "note": "This is a dummy token for testing purposes only"
}
```

### 2. JWT認証が必要なエンドポイント

#### Hello World (Authenticated)
```
GET /api/hello
Authorization: Bearer {JWT_TOKEN}
```

レスポンス例：
```json
{
  "message": "Hello World!",
  "timestamp": "2025-09-20T14:44:00.000Z"
}
```

## APIテスト方法

### VS Code REST Client 拡張を使用

`HelloWorldApi.http` ファイルを使用してAPIをテストできます：

1. **ダミートークンを取得**：
   ```
   POST http://localhost:5198/api/auth/dummy-token
   ```

2. **認証なしエンドポイントをテスト**：
   ```
   GET http://localhost:5198/api/hello/public
   ```

3. **認証付きエンドポイントをテスト**：
   ```
   GET http://localhost:5198/api/hello
   Authorization: Bearer {上記で取得したトークン}
   ```

### curl を使用

```bash
# ダミートークン取得
curl -X POST http://localhost:5198/api/auth/dummy-token

# 認証なしAPI
curl http://localhost:5198/api/hello/public

# 認証付きAPI（{TOKEN}を実際のトークンに置き換え）
curl -H "Authorization: Bearer {TOKEN}" http://localhost:5198/api/hello
```

## JWT認証について

現在の実装では**ダミー認証**を使用しています：

- トークンの検証は最小限（有効期限のみ）
- 署名検証はスキップ
- 本番環境では適切な JWT 設定に変更する必要があります

### 本番環境への変更点

`Program.cs` の JWT 設定を以下のように変更してください：

```csharp
options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true,           // Issuer検証を有効
    ValidateAudience = true,         // Audience検証を有効
    ValidateLifetime = true,
    ValidateIssuerSigningKey = true, // 署名検証を有効
    RequireExpirationTime = true,    // 有効期限必須
    ValidIssuer = "your-issuer",
    ValidAudience = "your-audience",
    IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes("your-production-secret-key")),
    ClockSkew = TimeSpan.Zero
};
```

## データベース設定

PostgreSQL 17 との接続設定は完了していますが、マイグレーションは実行されていません。

データベースエンティティを追加後、以下を実行してください：

```bash
# マイグレーション作成
dotnet ef migrations add InitialCreate

# マイグレーション実行
dotnet ef database update
```

## 開発のNext Steps

1. **データモデルの追加**: `Data/ApplicationDbContext.cs` にエンティティを追加
2. **マイグレーションの実行**: データベーススキーマの作成
3. **JWT認証の強化**: 本番環境向けの認証設定
4. **API機能の拡張**: CRUD操作等の追加エンドポイント
5. **ログ設定の改善**: 構造化ログとログレベルの設定