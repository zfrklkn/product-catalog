# Product Catalog API

.NET 10 · Clean Architecture · PostgreSQL (AWS RDS) · ECS Fargate · GitHub Actions

## Katmanlar

```
Domain          -> Entity + iş kuralları (hiçbir şeye bağımlı değil)
Application     -> Use-case'ler, DTO'lar, repository/UoW arayüzleri  (Domain'e bağımlı)
Infrastructure  -> EF Core + Npgsql, repository implementasyonları   (Application'a bağımlı)
Api             -> Minimal API, exception handling, DI wiring        (hepsini birleştirir)
```

## Lokal çalıştırma

```bash
docker compose up -d db
cd src/Api && dotnet run          # Development'ta migration otomatik uygulanır
```

İlk migration (bir kere):

```bash
dotnet tool install --global dotnet-ef
dotnet ef migrations add Initial \
  -p src/Infrastructure -s src/Api -o Persistence/Migrations
```

Endpoint'ler: `GET/POST /api/products`, `GET/PUT/DELETE /api/products/{id}`, `GET /health`

## AWS kurulumu (bir kere)

```bash
cd infra
terraform init
terraform apply -var="github_repo=<kullanici>/<repo>"
```

Çıktıdaki `github_deploy_role_arn` değerini GitHub repo'sunda
**Settings → Secrets → Actions → `AWS_DEPLOY_ROLE_ARN`** olarak ekle.

Terraform ECR'ye henüz image atılmadığı için ilk apply'da ECS servisi ayağa kalkamaz;
ilk `main` push'u image'ı basıp servisi düzeltir.

## CI/CD akışı

- PR: restore → build → test
- `main`'e push: test → OIDC ile AWS'ye giriş (kalıcı key yok) → Docker build → ECR push
  (tag = commit SHA) → ECS task definition güncelle → servis stabil olana kadar bekle

## Production'a çıkmadan önce

- ECS'i private subnet'e al (NAT veya VPC endpoint), ALB'ye HTTPS (ACM sertifikası) ekle
- `Trust Server Certificate=true` yerine RDS CA bundle ile `VerifyFull`
- Migration'ı startup yerine CI'da ayrı bir adım olarak çalıştır (çoklu instance'ta yarış olmasın)
- RDS: `skip_final_snapshot=false`, Multi-AZ, `deletion_protection=true`
- Terraform state için S3 backend + DynamoDB lock
