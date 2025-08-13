
# Project Title

BigFileSort is a project for sorting big files that cannot fit into memory.
It uses external sort, which includes chunking big file into smaller managebale chunks,
loading them into memory and sorting them, then merging them in pairs until one final chunk remains.

## Run Locally

Application accepts <filepath> as the argument.

```bash
  .\BigFileSort.exe C:\..\bigFile1G.txt
```
