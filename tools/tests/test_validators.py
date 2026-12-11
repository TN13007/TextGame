from __future__ import annotations
import importlib.util
import json
import tempfile
import unittest
from pathlib import Path

ROOT=Path(__file__).resolve().parents[2]
def load(name,path):
    spec=importlib.util.spec_from_file_location(name,ROOT/path)
    if spec is None or spec.loader is None:
        raise RuntimeError(f"Cannot load {path}")
    module=importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module
naming=load("naming","tools/check_project_naming.py")
markdown=load("markdown","tools/check_markdown.py")

class NamingTests(unittest.TestCase):
    def test_issue_scoped_branch(self):
        self.assertIsNotNone(naming.BRANCH.fullmatch("docs/12-engineering-standards"))
        self.assertIsNone(naming.BRANCH.fullmatch("docs/engineering-standards"))
    def test_project_paths(self):
        self.assertEqual([],naming.validate_path("scenes/dialogue/dialogue_screen.tscn"))
        self.assertEqual([],naming.validate_path("scripts/dialogue/DialogueController.cs"))
        self.assertTrue(naming.validate_path("Scenes/DialogueScreen.tscn"))
    def test_infrastructure_paths(self):
        self.assertEqual([],naming.validate_path("docs/CODING-STANDARDS.md"))
        self.assertEqual([],naming.validate_path("tools/check_project_naming.py"))
    def test_vendor_paths(self):
        self.assertEqual([],naming.validate_path("assets/characters/third_party/vendor/CharacterSheet.png"))
    def test_json_property_and_id(self):
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/"content.json"
            path.write_text(json.dumps({"characterId":"guard_captain","invalid_property":"x"}),encoding="utf-8")
            issues=naming.validate_json(str(path))
        self.assertTrue(any("invalid_property" in issue for issue in issues))
        self.assertFalse(any("guard_captain" in issue for issue in issues))
    def test_invalid_id(self):
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/"content.json"
            path.write_text(json.dumps({"id":"GuardCaptain"}),encoding="utf-8")
            issues=naming.validate_json(str(path))
        self.assertTrue(any("snake_case" in issue for issue in issues))
    def test_input_action_naming(self):
        with tempfile.TemporaryDirectory() as folder:
            path=Path(folder)/"project.godot"
            path.write_text('[input]\nmove_left={}\n[display]\nMoveWindow={}\n',encoding="utf-8")
            self.assertEqual([],naming.validate_input_actions(path))
            path.write_text('[input]\nMoveLeft={}\nmove-left={}\n[display]\n',encoding="utf-8")
            self.assertEqual(2,len(naming.validate_input_actions(path)))

class MarkdownTests(unittest.TestCase):
    def test_heading_anchor(self):
        self.assertIn("project-structure",markdown.anchors("# Project Structure"))
    def test_duplicate_heading_anchor(self):
        self.assertEqual({"setup","setup-1"},markdown.anchors("# Setup\n\n# Setup"))

if __name__=="__main__":
    unittest.main()
