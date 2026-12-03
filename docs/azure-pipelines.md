# Running the Azure Pipelines build

`azure-pipelines.yml` runs the same checks as the GitHub Actions workflow (`.github/workflows/ci.yml`). It also publishes test results, so they show up in the run's **Tests** tab.

| Azure Pipelines job | GitHub Actions job | Steps |
|---|---|---|
| Backend (.NET) | `backend` | SDK from `global.json` → restore → Release build → tests with TRX reports |
| Frontend (React) | `frontend` | Node from `.nvmrc` → cached `npm ci` → lint → typecheck → tests with a JUnit report → build |
| Docker image | `docker` | `docker build` of the production image |

## One-time setup

1. Sign in at [dev.azure.com](https://dev.azure.com) and create an organization, then a **project**. New projects are private, because Azure DevOps no longer allows creating public projects.
2. **Hosted agents.** A private project gets one free Microsoft-hosted job (up to 1,800 minutes a month) after the organization is linked to an Azure subscription: **Organization settings → Billing**. If you'd rather not link a subscription, you can register your own machine as a self-hosted agent instead.
3. In the project, open **Pipelines → New pipeline** (or **Create pipeline** for the first one) → **GitHub**.
4. Sign in to GitHub if asked, choose the `signature-studio` repository, and select **Approve & install** for the Azure Pipelines app if GitHub asks.
5. Azure Pipelines should find the existing `azure-pipelines.yml`. If it suggests a template instead, pick the option for an existing YAML file and choose `/azure-pipelines.yml`. Don't commit a generated file.
6. Select **Run**. The pipeline then runs on every push to `main` and on pull requests to `main`.

## Status badge

1. **Pipelines** → select the pipeline → the **⋯** (more actions) menu → **Status badge**.
2. Copy the Markdown from **Sample markdown** and add it next to the GitHub Actions badge at the top of `README.md`.

Badges of private projects are visible anonymously unless **Project settings → Pipelines → Settings → Disable anonymous access to badges** is turned on.
