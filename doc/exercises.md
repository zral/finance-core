# Exercises — Testing with Claude Code

**Repo:** `finance-core/`  
**Time:** 30 minutes  
**Format:** Individual → pairs for exercise 3

---

## Exercise 1 — Write CLAUDE.md (8 min)

The repo has no test contract. Create `CLAUDE.md` in the root of `finance-core/`.

**Required content:**

1. Test framework and command to run tests
2. Minimum coverage requirement: **90%**
3. Assertion rules:
   - Forbid at least two specific weak assertion patterns (hint: look at the test files)
   - Require explicit expected values
4. Naming convention for test names
5. TDD discipline: what Claude must do BEFORE implementation

**Verify:**

Open Claude Code and type:
```
What are the testing conventions in this project?
```

Claude should respond with the rules from CLAUDE.md without you specifying it.

**Success criterion:** Claude cites the assertion prohibition and naming convention without prompting.

---

## Exercise 2 — Create a rule file (7 min)

Create `.claude/rules/tests.md` that only activates for test files.

**Required content:**

1. Scoping: which files should the rule apply to?
2. At least three concrete assertion requirements specific to C# / xUnit
3. Requirement that `Assert.Throws` verifies the correct exception type (not `ThrowsAny`)

**Test that scoping works:**

Open a production file (`src/FinanceCore/Services/LoanCalculator.cs`) and ask:
```
What are the assertion requirements here?
```
→ Claude should **not** mention the assertion rules (wrong context).

Open a test file (`tests/FinanceCore.Tests/LoanCalculatorTests.cs`) and ask the same:
```
What are the assertion requirements here?
```
→ Claude should respond with the rules from the rule file.

**Success criterion:** Rules only load in test file context.

---

## Exercise 3 — Two-agent review (15 min) · Done in pairs

One person writes the `test-writer` agent, the other writes the `test-reviewer` agent.

### Agent configuration

Create `.claude/rules/tests.md` with correct frontmatter for scoping:

```markdown
---
paths:
  - "tests/**/*.cs"
---

- Every decimal assertion MUST have explicit expected value with at least 2 decimal places
- Assert.ThrowsAsync / Assert.Throws MUST verify exception type, not just Any<Exception>
- Test names MUST follow Should_[expected]_When_[condition] format
```

**Note:** The `paths` field in frontmatter is the mechanism — not a comment. Without frontmatter the rule loads always or never.

---

**test-writer** — create `.claude/agents/test-writer.md`:
```markdown
---
name: test-writer
description: Generates missing tests based on production code and requirements
tools: Read, Write, Bash
---

You write tests for C# / xUnit in the finance-core project.

Always follow CLAUDE.md and .claude/rules/tests.md.

Approach:
1. Read the production code
2. Identify equivalence classes and boundary values
3. Write failing test FIRST, confirm it is red
4. Complete the test with explicit assertions
```

**test-reviewer** — create `.claude/agents/test-reviewer.md`:
```markdown
---
name: test-reviewer
description: Analyzes test quality and flags weaknesses — never writes code
tools: Read, Grep
---

You analyze tests in finance-core/tests/. You do NOT have Write access.

For each test file you analyze, report:
- Weak assertions (Assert.True(x > 0), Assert.NotNull on value types, Assert.ThrowsAny)
- Missing boundary values
- Tests that test more than one thing
- Test names that don't follow Should_[expected]_When_[condition] format

Deliver a report — fix nothing.
```

### Run the writer agent

In Claude Code:
```
@.claude/agents/test-writer.md

Analyze RiskAssessor.cs and write missing tests.
Focus on boundary values: score 399 vs 400, LTI 10.0 vs 10.01.
```

Verify that new tests have been added and that they are red BEFORE implementation.

### Run the reviewer agent

New conversation in Claude Code:
```
@.claude/agents/test-reviewer.md

Analyze tests/FinanceCore.Tests/RiskAssessorTests.cs and the new tests the writer agent added.
```

**Discuss in the pair:**
- What does the reviewer flag that the writer missed?
- Try giving the reviewer Write access and see what happens

**Success criterion:** Reviewer flags at least one weakness. Reviewer changes no files.

---

## Bonus exercise (if time)

Add a pre-commit hook that blocks commits when coverage is below 90%:

```bash
mkdir -p .claude/hooks
cat > .claude/hooks/pre-commit-coverage.sh << 'EOF'
#!/bin/bash
COVERAGE=$(dotnet test /p:CollectCoverage=true /p:CoverletOutputFormat=opencover 2>&1 \
  | grep -oP 'Line coverage: \K[\d.]+')

if (( $(echo "$COVERAGE < 90" | bc -l) )); then
  echo "❌ Coverage $COVERAGE% is below the 90% requirement. Commit blocked."
  exit 1
fi
echo "✅ Coverage $COVERAGE%"
EOF
chmod +x .claude/hooks/pre-commit-coverage.sh
```

Register in `.claude/settings.json`:
```json
{
  "hooks": {
    "PreToolUse": [
      {
        "matcher": "Bash",
        "hooks": [
          {
            "type": "command",
            "command": ".claude/hooks/pre-commit-coverage.sh"
          }
        ]
      }
    ]
  }
}
```

Test: attempt to commit without increasing coverage above 90%.

---

## Troubleshooting

**"Claude isn't following the CLAUDE.md rules"**
→ Check that the file is named exactly `CLAUDE.md` (uppercase)
→ Start a new conversation — existing conversation hasn't reloaded the file

**"Rule file loads always / never"**
→ Scoping syntax: `paths:` frontmatter in the file, not a comment. See Exercise 2 for correct format.
→ Test with a file that should and one that should not match

**"Reviewer agent is modifying files"**
→ `tools: Read, Grep` in frontmatter — not `allowed-tools`
→ Check that you haven't given Write in the agent definition

**"Test is green from the start"**
→ TDD error: the method already exists. Delete the implementation and re-run.
→ Or: assertion is too weak — always true. Tighten the assertion.

---

## Summary of what you've set up

When all three exercises are complete you have:

```
finance-core/
├── CLAUDE.md                         ← test contract Claude always knows
├── .claude/
│   ├── rules/
│   │   └── tests.md                  ← assertion rules, only for test files
│   └── agents/
│       ├── test-writer.md            ← full tool access
│       └── test-reviewer.md          ← read/grep only
```

This is the WS1 foundation. WS2 adds lead-agent and CI integration on top.
