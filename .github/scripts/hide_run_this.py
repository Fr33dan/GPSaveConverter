"""Hides an issue comment that asks readers to run something downloaded from the internet.

Bots post such comments on new issues within seconds, dressed up as a fix for the reported
problem. The comment is hidden as spam, which the maintainer can undo, and a reply warns the
reporter, who has usually had the comment's text by email already.

Run by .github/workflows/hide-run-this.yml. To try the patterns on some text without GitHub:

    python hide_run_this.py --check < comment.txt
"""

import json
import os
import re
import sys
import urllib.request

# Each pattern is something a comment has no reason to contain except to get a command run that
# fetches and starts a program. Matching is case-insensitive.
PATTERNS = [
    r"\biex\b",
    r"invoke-expression",
    r"\birm\b",
    r"invoke-restmethod",
    r"\biwr\b",
    r"invoke-webrequest",
    r"downloadstring",
    r"downloadfile",
    r"net\.webclient",
    r"start-bitstransfer",
    r"frombase64string",
    r"-e(nc|ncodedcommand)?\s+[a-z0-9+/=]{20,}",
    r"\bmshta\b",
    r"certutil[^\n]*-urlcache",
    r"bitsadmin[^\n]*/transfer",
    r"regsvr32[^\n]*/i:",
    r"\b(curl|wget)\b[^\n|]*\|\s*(ba|z)?sh\b",
    r"powershell[^\n]*https?://",
    r"start-process[^\n]*https?://",
    r"\bcmd(\.exe)?\s+/c\b[^\n]*https?://",
]
COMPILED = [re.compile(p, re.IGNORECASE) for p in PATTERNS]

# Comments from these are never hidden: the maintainer's, and those of anyone given access.
TRUSTED = {"OWNER", "MEMBER", "COLLABORATOR"}

WARNING = """\
A comment here was hidden automatically. It asked readers to run a command that downloads something \
from the internet and starts it, which is how malware gets onto a PC. **Do not run it.** This project \
never asks anyone to run a command or download a program.

If you already ran it, disconnect the PC from the internet, run a Microsoft Defender Offline scan, and \
change your passwords from another device.

If it was your comment and it was hidden by mistake, say so here and the maintainer will look at it.

cc @Fr33dan
"""


def matches(text):
    """Returns the patterns the text matches."""
    return [p.pattern for p in COMPILED if p.search(text or "")]


def api(method, url, token, body=None):
    data = None if body is None else json.dumps(body).encode("utf-8")
    request = urllib.request.Request(url, data=data, method=method)
    request.add_header("Authorization", "Bearer " + token)
    request.add_header("Accept", "application/vnd.github+json")
    request.add_header("User-Agent", "hide-run-this")
    if data is not None:
        request.add_header("Content-Type", "application/json")
    with urllib.request.urlopen(request, timeout=30) as response:
        return json.loads(response.read().decode("utf-8") or "null")


def graphql(token, query, variables):
    result = api("POST", "https://api.github.com/graphql", token, {"query": query, "variables": variables})
    if result.get("errors"):
        raise RuntimeError(json.dumps(result["errors"]))
    return result["data"]


def handle(comment, issue_number, repo, token, check_trust):
    login = comment["user"]["login"]
    if check_trust and comment.get("author_association") in TRUSTED:
        print(f"Comment by {login} is from someone trusted; left alone.")
        return
    found = matches(comment.get("body"))
    if not found:
        print(f"Comment by {login} asks nothing to be run.")
        return
    print(f"Comment by {login} matches {found}.")

    node = comment["node_id"]
    state = graphql(token, "query($id: ID!) { node(id: $id) { ... on Minimizable { isMinimized } } }", {"id": node})
    if state["node"]["isMinimized"]:
        print("It is hidden already.")
        return
    graphql(token,
            "mutation($id: ID!) { minimizeComment(input: {subjectId: $id, classifier: SPAM}) "
            "{ minimizedComment { isMinimized } } }",
            {"id": node})
    print("Hidden as spam.")
    api("POST", f"https://api.github.com/repos/{repo}/issues/{issue_number}/comments", token, {"body": WARNING})
    print("Warning posted.")


def main():
    if "--check" in sys.argv:
        found = matches(sys.stdin.read())
        print("\n".join(found) if found else "no match")
        return 1 if found else 0

    token = os.environ["GITHUB_TOKEN"]
    repo = os.environ["GITHUB_REPOSITORY"]
    with open(os.environ["GITHUB_EVENT_PATH"], encoding="utf-8") as f:
        event = json.load(f)

    if "comment" in event:
        handle(event["comment"], event["issue"]["number"], repo, token, check_trust=True)
    else:
        # Started by hand with a comment's ID, to try the workflow on a comment of one's own.
        comment_id = event["inputs"]["comment_id"]
        comment = api("GET", f"https://api.github.com/repos/{repo}/issues/comments/{comment_id}", token)
        issue_number = comment["issue_url"].rsplit("/", 1)[1]
        handle(comment, issue_number, repo, token, check_trust=False)
    return 0


if __name__ == "__main__":
    sys.exit(main())
