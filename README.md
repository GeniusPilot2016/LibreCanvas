<img width="1227" height="433" alt="librecanvas_banner" src="https://github.com/user-attachments/assets/86d4cbb2-4d83-4769-925b-45a6aa96195b" />

# LibreCanvas

**An open-source image editor bringing painting, image editing, and AI-assisted creative workflows together.**

LibreCanvas is a C# desktop application for Windows. It is in active alpha development; the interface and feature set may change, and it is not yet a production-ready stable release.

[![GitHub stars](https://img.shields.io/github/stars/GeniusPilot2016/LibreCanvas?style=social)](https://github.com/GeniusPilot2016/LibreCanvas/stargazers)
[![Downloads](https://img.shields.io/github/downloads/GeniusPilot2016/LibreCanvas/total?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas/releases)
[![License](https://img.shields.io/github/license/GeniusPilot2016/LibreCanvas?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas/blob/main/LICENSE)
[![Top language](https://img.shields.io/github/languages/top/GeniusPilot2016/LibreCanvas?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas)
[![AI Powered](https://img.shields.io/badge/AI-Powered-7C4DFF?style=flat&logo=artificialintelligence&logoColor=white)](https://github.com/GeniusPilot2016/LibreCanvas)
[![Last commit](https://img.shields.io/github/last-commit/GeniusPilot2016/LibreCanvas?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas/commits/master)
[![Issues](https://img.shields.io/github/issues-raw/GeniusPilot2016/LibreCanvas?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas/issues)
[![PRs](https://img.shields.io/github/issues-pr/GeniusPilot2016/LibreCanvas?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas/pulls)
[![GitHub forks](https://img.shields.io/github/forks/GeniusPilot2016/LibreCanvas?style=social)](https://github.com/GeniusPilot2016/LibreCanvas/network/members)
[![Alpha](https://img.shields.io/badge/status-alpha-orange?style=flat-square)](https://github.com/GeniusPilot2016/LibreCanvas/releases)

![LibreCanvas](https://github.com/user-attachments/assets/c9193b40-db85-45fa-aaf1-e97538798c2b)

## Try the latest alpha

The current release is **[0.26.0-alpha](https://github.com/GeniusPilot2016/LibreCanvas/releases/tag/0.26.0-alpha)**. Choose the build for your Windows device:

- [Windows x64](https://github.com/GeniusPilot2016/LibreCanvas/releases/download/0.26.0-alpha/librecanvas-0.26.0-alpha-x64.zip)
- [Windows ARM64](https://github.com/GeniusPilot2016/LibreCanvas/releases/download/0.26.0-alpha/librecanvas-0.26.0-alpha-arm64.zip)
- [All releases](https://github.com/GeniusPilot2016/LibreCanvas/releases)

These are portable ZIP packages; no installer is required. Download and extract the ZIP, open the `LibreCanvas` folder, and run `LibreCanvas.exe`. Windows may show a security prompt for downloaded software.

### System requirements

- Windows 10 version 2004 or later, or Windows 11 (recommended)
- 64-bit x64 or ARM64 processor
- 2 GB RAM minimum; 4 GB recommended
- 250 MB storage minimum

## What to expect in the alpha

Recent releases have introduced a tab system for working with multiple images, rulers and guides for alignment, and a Clone Stamp Tool for retouching. LibreCanvas is still evolving, so expect bugs, incomplete workflows, and changes between releases. See the [0.26.0-alpha release notes](https://github.com/GeniusPilot2016/LibreCanvas/releases/tag/0.26.0-alpha) for details.

The project aims to combine traditional painting and image editing with AI-assisted workflows. AI capabilities and integrations are still under development; the concepts below do not mean that each feature is available in the current release.

### Editing workspace

<img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/8716121e-e425-4e9b-bbc4-fb72d4c365ce" />

<img width="298" height="702" alt="image" src="https://github.com/user-attachments/assets/8ea0d991-45a7-49f9-9d9b-384c6e54a024" />

<img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/651f7501-7cec-4083-9824-3a4429ded5e1" />

### AI-assisted workflows in development

The following images illustrate the project's intended direction. Availability depends on ongoing development and future backend integrations.

- Text-to-image generation

  <img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/c16aae46-cf66-4674-b0eb-e2fa144e3688" />

- AI editing of existing images

  <img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/2cb3cf82-b87c-4df5-9807-15975c613a55" />

- Selection-based editing

  <img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/c5990e24-7b48-4f0a-b660-eb69741ec339" />

- Background removal

  <img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/9c3bc1b2-c338-4e44-899c-029592d1fac9" />

- Reference images and continued editing of generated results

  <img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/40e15f8b-f9e3-4f1b-9fc2-5a6e011dd8bc" />

  <img width="1920" height="1140" alt="image" src="https://github.com/user-attachments/assets/dfffacb8-e595-4e33-a9f0-5780d9796131" />

## AI backend direction

LibreCanvas is being designed to support different AI services and models over time. Possible future integrations include Stable Diffusion, Hugging Face Diffusers, local or self-hosted models, and image-to-image or inpainting workflows. These are areas of exploration, not a list of currently supported backends. AI availability, limits, pricing, and results will depend on the eventual integrations.

## Build from source

1. Clone the repository:

   ```bash
   git clone https://github.com/GeniusPilot2016/LibreCanvas.git
   cd LibreCanvas
   ```

2. Open `LibreCanvas.slnx` in Visual Studio or another compatible .NET development environment.
3. Follow the solution's project configuration to choose the startup project and required .NET SDK, then build and run.

## Roadmap

Current development priorities include reliable canvas creation and image opening, essential editing operations, undo and redo, image saving and export, useful AI error handling, performance, and a repeatable build process. These are goals, not commitments that each feature is available today or scheduled for a particular release.

## Contributing and reporting issues

Feedback, testing, bug reports, and code contributions are welcome. Before opening an issue, check for an existing report. For a useful bug report, include:

- Windows version and .NET version, if known
- Steps to reproduce
- Expected and actual behavior
- Error messages or screenshots
- Whether the issue affects standard editing or an AI workflow

[Open an issue](https://github.com/GeniusPilot2016/LibreCanvas/issues) · [Browse existing issues](https://github.com/GeniusPilot2016/LibreCanvas/issues)

## Project history

LibreCanvas was previously called **ArtFusion**. It began as a visual-programming course project for a school exhibition and continued as an open-source image editor. The name LibreCanvas reflects the project's open-source philosophy and its focus on a flexible digital canvas.

## License

LibreCanvas is distributed under the [GNU General Public License v3.0](LICENSE).
