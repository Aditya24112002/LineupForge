import os
from pathlib import Path
from collections import Counter

# ==============================
# Configuration
# ==============================

ROOT_DIRECTORY = r"C:\Aditya\Projects\LineupForge"     # Change this
OUTPUT_TREE = "project_tree.txt"
OUTPUT_SUMMARY = "project_summary.md"

# Folders to ignore
IGNORE_FOLDERS = {
    ".git",
    "__pycache__",
    ".idea",
    ".vscode",
    "node_modules",
    ".venv",
    "venv",
    "dist",
    "build",
    ".pytest_cache",
}

# File extensions to ignore
IGNORE_EXTENSIONS = {
    ".pyc",
    ".pyo",
    ".obj",
    ".dll",
    ".exe",
    ".so",
}

# ==============================
# Tree Generator
# ==============================

file_counter = Counter()
total_files = 0
total_folders = 0


def tree(directory: Path, prefix=""):
    global total_files
    global total_folders

    entries = sorted(
        [
            e for e in directory.iterdir()
            if e.name not in IGNORE_FOLDERS
            and e.suffix not in IGNORE_EXTENSIONS
        ],
        key=lambda x: (x.is_file(), x.name.lower())
    )

    lines = []

    for index, entry in enumerate(entries):
        connector = "└── " if index == len(entries) - 1 else "├── "

        if entry.is_dir():
            total_folders += 1
            lines.append(prefix + connector + entry.name + "/")

            extension = "    " if index == len(entries) - 1 else "│   "
            lines.extend(tree(entry, prefix + extension))

        else:
            total_files += 1
            file_counter[entry.suffix.lower() or "<no extension>"] += 1
            lines.append(prefix + connector + entry.name)

    return lines


# ==============================
# Run
# ==============================

root = Path(ROOT_DIRECTORY)

lines = [root.name + "/"]
lines.extend(tree(root))

with open(OUTPUT_TREE, "w", encoding="utf-8") as f:
    f.write("\n".join(lines))

with open(OUTPUT_SUMMARY, "w", encoding="utf-8") as f:

    f.write("# Project Summary\n\n")
    f.write(f"Root Folder: {root}\n\n")

    f.write(f"Total folders: {total_folders}\n")
    f.write(f"Total files: {total_files}\n\n")

    f.write("## File Types\n\n")

    for ext, count in sorted(file_counter.items()):
        f.write(f"- {ext}: {count}\n")

print(f"Tree saved to {OUTPUT_TREE}")
print(f"Summary saved to {OUTPUT_SUMMARY}")