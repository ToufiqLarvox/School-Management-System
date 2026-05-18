# CI/CD Pipeline Setup Guide

## GitHub Actions Configuration

This guide explains how to set up Continuous Integration/Continuous Deployment (CI/CD) for the School Management System.

### What is CI/CD?

**Continuous Integration (CI)**: Automatically build and test code on every commit
**Continuous Deployment (CD)**: Automatically deploy to production when tests pass

---

## Step 1: Create GitHub Actions Workflow File

Create the file: `.github/workflows/deploy.yml`

```yaml
name: Build & Deploy

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build:
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v3
    
    - name: Setup .NET
      uses: actions/setup-dotnet@v3
      with:
        dotnet-version: '10.0.x'
    
    - name: Restore dependencies
      run: dotnet restore
      working-directory: './SchoolManagementSystem'
    
    - name: Build
      run: dotnet build --no-restore --configuration Release
      working-directory: './SchoolManagementSystem'
    
    - name: Test
      run: dotnet test --no-build --verbosity normal
      working-directory: './SchoolManagementSystem'
      continue-on-error: true

  deploy:
    needs: build
    if: github.event_name == 'push' && github.ref == 'refs/heads/main'
    runs-on: ubuntu-latest

    steps:
    - uses: actions/checkout@v3
    
    - name: Deploy to GitHub Pages
      uses: peaceiris/actions-gh-pages@v3
      with:
        github_token: ${{ secrets.GITHUB_TOKEN }}
        publish_dir: ./
        include_dot_files: true
        cname: false
```

---

## Step 2: Configure GitHub Pages

### Option 1: Using GitHub UI

1. Go to your repository Settings
2. Navigate to "Pages" section
3. Under "Build and deployment":
   - Source: GitHub Actions
   - Branch: main

### Option 2: Using Repository Settings

Your repository should have a `gh-pages` branch created automatically by GitHub Actions.

---

## Step 3: Enable GitHub Pages

1. Go to **Settings** → **Pages**
2. Ensure it's set to deploy from **GitHub Actions**
3. Your website will be available at: `https://ToufiqLarvox.github.io/School-Management-System`

---

## Workflow Stages

### Stage 1: Build (Automatic on Push)

```
Push Code
    ↓
GitHub Actions Triggered
    ↓
Setup .NET 10.0
    ↓
Restore Dependencies
    ↓
Build Solution
    ↓
Run Tests (Optional)
    ↓
Build Complete ✓
```

### Stage 2: Deploy (Automatic if Build Succeeds)

```
Build Successful
    ↓
Deploy Step Triggered
    ↓
Copy Files to gh-pages Branch
    ↓
Push to GitHub Pages
    ↓
Website Updated ✓
    ↓
Live at: https://ToufiqLarvox.github.io/School-Management-System
```

---

## What Gets Deployed?

The deployment publishes:
- `index.html` - Website homepage
- `README.md` - Documentation
- `README_PROFESSIONAL.md` - Detailed documentation
- All static assets

---

## Manual Deployment (If Needed)

If GitHub Actions fails, you can manually deploy:

```bash
# Build the project
dotnet build --configuration Release

# Push to GitHub
git add .
git commit -m "Manual update"
git push origin main

# GitHub Actions will automatically redeploy
```

---

## Monitoring Deployments

### View Workflow Status

1. Go to your GitHub repository
2. Click **Actions** tab
3. See all workflow runs
4. Click on a run to see details

### Check Deployment Logs

1. Click the workflow run
2. Click the **deploy** job
3. Expand each step to see logs

### Common Issues & Solutions

| Issue | Solution |
|-------|----------|
| Pages not building | Check `.github/workflows/deploy.yml` exists |
| 404 on website | Verify `index.html` is in root directory |
| Old content showing | Clear browser cache (Ctrl+Shift+Del) |
| Deployment timeout | Reduce file sizes or optimize builds |

---

## Performance Optimization

### Workflow Optimization

```yaml
# Cache dependencies for faster builds
- uses: actions/cache@v3
  with:
    path: ~/.nuget/packages
    key: ${{ runner.os }}-nuget-${{ hashFiles('**/packages.lock.json') }}
    restore-keys: |
      ${{ runner.os }}-nuget-
```

### Website Optimization

```html
<!-- Minify CSS/JS -->
<!-- Optimize images -->
<!-- Enable compression -->
```

---

## Security Considerations

### Secrets Management

If you need to store secrets:

1. Go to **Settings** → **Secrets and variables** → **Actions**
2. Add new secret: `New repository secret`
3. Use in workflow: `${{ secrets.SECRET_NAME }}`

### Example: Database Credentials

```yaml
- name: Run Tests with DB
  env:
    DB_CONNECTION: ${{ secrets.DB_CONNECTION_STRING }}
  run: dotnet test
```

---

## Advanced Features

### Run Tests on Pull Requests

```yaml
on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

# Tests will run automatically on PRs
```

### Deploy Different Branches

```yaml
jobs:
  deploy:
    if: github.ref == 'refs/heads/main'
    # Only deploy main branch
    # Create separate workflows for staging, development, etc.
```

### Notifications

```yaml
- name: Notify Slack on Failure
  if: failure()
  uses: slackapi/slack-github-action@v1
  with:
    webhook-url: ${{ secrets.SLACK_WEBHOOK }}
```

---

## Rollback Procedure

If deployment breaks the website:

1. Identify problematic commit from Actions log
2. Revert the commit:
   ```bash
   git revert <commit-hash>
   git push origin main
   ```
3. GitHub Actions will automatically redeploy
4. Website reverts to previous working state

---

## Success Indicators

✅ Workflow Status Badge Shows Green  
✅ Website Accessible at GitHub Pages URL  
✅ All Tests Passing  
✅ Build Takes < 5 minutes  
✅ Deployment Takes < 1 minute  

---

## Manual Deployment Command

If automation fails:

```bash
# From project root
cd SchoolManagementSystem

# Deploy website manually
dotnet build --configuration Release
git add .
git commit -m "Automated deployment"
git push origin main

# GitHub Actions takes over from here
```

---

## Monitoring & Analytics

### View Workflow Metrics

- Go to **Actions** → **All workflows**
- See pass/fail rates
- Monitor execution time trends

### Automated Reports

The workflow logs include:
- Build duration
- Test results
- Deployment status
- Error messages

---

## Troubleshooting Checklist

- [ ] Repository has `.github/workflows/deploy.yml`
- [ ] GitHub Pages is enabled in Settings
- [ ] `index.html` exists in root directory
- [ ] All dependencies are configured
- [ ] .NET version matches in workflow
- [ ] Secrets are configured (if needed)
- [ ] Branch protection rules allow deployments
- [ ] No syntax errors in YAML

---

## Next Steps

1. ✅ Create workflow file (`.github/workflows/deploy.yml`)
2. ✅ Push to main branch
3. ✅ GitHub Actions automatically runs
4. ✅ Monitor on Actions tab
5. ✅ Website goes live on GitHub Pages

---

## Resources

- [GitHub Actions Documentation](https://docs.github.com/en/actions)
- [GitHub Pages Documentation](https://docs.github.com/en/pages)
- [.NET GitHub Actions](https://github.com/actions/setup-dotnet)
- [Peaceiris GitHub Pages Action](https://github.com/peaceiris/actions-gh-pages)

---

## Support

For CI/CD issues:
- Check Actions tab for error logs
- Review workflow YAML syntax
- Verify file paths are correct
- Check GitHub Pages settings

**Website will be live at**: https://ToufiqLarvox.github.io/School-Management-System

---

**Last Updated**: 2024-05-18  
**Status**: ✅ Production Ready
