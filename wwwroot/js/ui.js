(function () {
  "use strict";

  var STORAGE_KEY = "rr-theme";
  var VALID_THEMES = ["light", "dark"];
  var root = document.documentElement;

  function normalizeTheme(value) {
    if (value === "midnight") return "dark";
    return VALID_THEMES.indexOf(value) !== -1 ? value : null;
  }

  function getPreferredTheme() {
    try {
      var saved = normalizeTheme(localStorage.getItem(STORAGE_KEY));
      if (saved) {
        return saved;
      }
    } catch (_) {
    }
    if (window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches) {
      return "dark";
    }
    return "light";
  }

  function applyTheme(theme) {
    var activeTheme = normalizeTheme(theme) || "light";
    var isDarkVariant = activeTheme === "dark";

    root.setAttribute("data-theme", activeTheme);
    root.classList.toggle("theme-light", activeTheme === "light");
    root.classList.toggle("theme-dark", isDarkVariant);
    root.classList.remove("theme-midnight");
    root.classList.toggle("dark", isDarkVariant);
    root.style.colorScheme = activeTheme;

    document.querySelectorAll("[data-theme-option]").forEach(function (btn) {
      var option = btn.getAttribute("data-theme-option");
      var isSelected = option === activeTheme;
      btn.setAttribute("aria-pressed", String(isSelected));
      btn.classList.toggle("is-active", isSelected);
    });

    document.querySelectorAll("[data-theme-toggle]").forEach(function (btn) {
      btn.setAttribute("aria-pressed", String(isDarkVariant));
      btn.setAttribute("title", isDarkVariant ? "Switch to Light Mode" : "Switch to Dark Mode");

      var label = btn.querySelector("[data-theme-label]");
      if (label) {
        label.textContent = isDarkVariant ? "Light mode" : "Dark mode";
      }

      var stateBadge = btn.querySelector("[data-theme-state]");
      if (stateBadge) {
        stateBadge.textContent = activeTheme.charAt(0).toUpperCase() + activeTheme.slice(1);
      }
    });
  }

  function setTheme(theme) {
    var next = normalizeTheme(theme) || "light";
    try {
      localStorage.setItem(STORAGE_KEY, next);
    } catch (_) {
    }
    applyTheme(next);
  }

  function initThemeToggle() {
    applyTheme(getPreferredTheme());

    document.querySelectorAll("[data-theme-option]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        setTheme(btn.getAttribute("data-theme-option"));
      });
    });

    document.querySelectorAll("[data-theme-toggle]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        var current = root.getAttribute("data-theme");
        var next = current === "light" ? "dark" : "light";
        setTheme(next);
      });
    });
  }

  function initHeaderMenu() {
    var toggle = document.querySelector("[data-header-menu-toggle]");
    var menu = document.querySelector("[data-header-menu]");
    if (!toggle || !menu) return;

    function setOpen(open) {
      menu.classList.toggle("hidden", !open);
      toggle.setAttribute("aria-expanded", String(open));
    }

    toggle.addEventListener("click", function (event) {
      event.stopPropagation();
      setOpen(menu.classList.contains("hidden"));
    });

    document.addEventListener("click", function (event) {
      if (!menu.classList.contains("hidden") && !menu.contains(event.target) && !toggle.contains(event.target)) {
        setOpen(false);
      }
    });

    document.addEventListener("keydown", function (event) {
      if (event.key === "Escape" && !menu.classList.contains("hidden")) {
        setOpen(false);
        toggle.focus();
      }
    });
  }

  function manilaParts(date) {
    var parts = new Intl.DateTimeFormat("en-US", {
      timeZone: "Asia/Manila",
      hour: "numeric",
      minute: "2-digit",
      second: "2-digit",
      hour12: true
    }).formatToParts(date);
    var bag = {};
    parts.forEach(function (part) {
      if (part.type !== "literal") bag[part.type] = part.value;
    });
    return bag;
  }

  function formatManilaClock(date) {
    var bag = manilaParts(date);
    var minute = bag.minute || "00";
    var second = bag.second || "00";
    var dayPeriod = (bag.dayPeriod || "").toUpperCase();
    return (bag.hour || "12") + ":" + minute + ":" + second + (dayPeriod ? " " + dayPeriod : "");
  }

  function initLiveClock() {
    var nodes = document.querySelectorAll("[data-live-clock]");
    if (!nodes.length) return;

    function tick() {
      var label = formatManilaClock(new Date());
      nodes.forEach(function (node) {
        node.textContent = label;
      });
    }

    tick();
    window.setInterval(tick, 1000);
  }

  function initLiveStatus() {
    var root = document.querySelector("[data-live-status]");
    if (!root) return;

    var lastMinute = manilaParts(new Date()).minute;
    window.setInterval(function () {
      var minute = manilaParts(new Date()).minute;
      if (minute === lastMinute) return;
      lastMinute = minute;

      var modal = document.querySelector("[data-confirm-modal]");
      if (modal && !modal.classList.contains("hidden")) return;

      var active = document.activeElement;
      if (active && (active.tagName === "INPUT" || active.tagName === "TEXTAREA" || active.tagName === "SELECT")) return;

      window.location.reload();
    }, 1000);
  }

  function initAlerts() {
    document.querySelectorAll("[data-dismiss-alert]").forEach(function (btn) {
      btn.addEventListener("click", function () {
        var alertEl = btn.closest("[data-alert]");
        if (alertEl) {
          alertEl.remove();
        }
      });
    });
  }

  function initOtpInputs() {
    var form = document.querySelector("[data-otp-form]");
    var group = document.querySelector("[data-otp-group]");
    var hiddenInput = document.querySelector("[data-otp-hidden]");
    if (!group || !hiddenInput) return;

    var digits = Array.prototype.slice.call(group.querySelectorAll("[data-otp-digit]"));
    if (!digits.length) return;

    function syncHidden() {
      hiddenInput.value = digits.map(function (el) {
        return (el.value || "").replace(/\D/g, "").slice(0, 1);
      }).join("");
    }

    digits.forEach(function (input, idx) {
      input.addEventListener("input", function () {
        var cleaned = (input.value || "").replace(/\D/g, "");
        if (cleaned.length > 1) {
          for (var i = 0; i < digits.length; i++) {
            digits[i].value = cleaned.charAt(i) || "";
          }
          var targetIdx = Math.min(cleaned.length, digits.length - 1);
          digits[targetIdx].focus();
        } else {
          input.value = cleaned;
          if (cleaned && idx < digits.length - 1) {
            digits[idx + 1].focus();
          }
        }
        syncHidden();
      });

      input.addEventListener("keydown", function (event) {
        if (event.key === "Backspace" && !input.value && idx > 0) {
          digits[idx - 1].focus();
          digits[idx - 1].value = "";
          syncHidden();
        } else if (event.key === "ArrowLeft" && idx > 0) {
          digits[idx - 1].focus();
        } else if (event.key === "ArrowRight" && idx < digits.length - 1) {
          digits[idx + 1].focus();
        }
      });

      input.addEventListener("paste", function (event) {
        var pasted = (event.clipboardData || window.clipboardData).getData("text") || "";
        var nums = pasted.replace(/\D/g, "").slice(0, digits.length);
        if (!nums) return;
        event.preventDefault();
        for (var i = 0; i < digits.length; i++) {
          digits[i].value = nums.charAt(i) || "";
        }
        digits[Math.min(nums.length, digits.length - 1)].focus();
        syncHidden();
      });
    });

    if (form) {
      form.addEventListener("submit", syncHidden);
    }

    syncHidden();
  }

  function initOtpCountdown() {
    var el = document.querySelector("[data-otp-countdown]");
    if (!el) return;

    var remaining = parseInt(el.getAttribute("data-otp-countdown") || "600", 10);
    if (isNaN(remaining) || remaining < 0) remaining = 0;

    function format(seconds) {
      var m = Math.floor(seconds / 60);
      var s = seconds % 60;
      return String(m).padStart(2, "0") + ":" + String(s).padStart(2, "0");
    }

    el.textContent = format(remaining);
    if (remaining <= 0) return;

    var timer = window.setInterval(function () {
      remaining -= 1;
      if (remaining <= 0) {
        el.textContent = "00:00";
        window.clearInterval(timer);
        return;
      }
      el.textContent = format(remaining);
    }, 1000);
  }

  function initStudentBottomSheet() {
    var sheet = document.querySelector("[data-bottom-sheet]");
    if (!sheet) return;

    var handle = sheet.querySelector("[data-sheet-handle]");
    var toggle = sheet.querySelector("[data-sheet-toggle]");
    var toggleLabel = sheet.querySelector("[data-sheet-toggle-label]");
    var chevron = sheet.querySelector("[data-sheet-chevron]");
    var timetable = sheet.querySelector("[data-sheet-timetable]");
    var backdrop = document.querySelector("[data-sheet-backdrop]");
    var expanded = false;

    function setExpanded(next) {
      expanded = Boolean(next);
      if (timetable) timetable.classList.toggle("hidden", !expanded);
      if (backdrop) backdrop.classList.toggle("hidden", !expanded);
      if (toggle) toggle.setAttribute("aria-expanded", String(expanded));
      if (toggleLabel) toggleLabel.textContent = expanded ? "Less" : "Schedule";
      if (chevron) chevron.style.transform = expanded ? "rotate(180deg)" : "";
    }

    if (toggle) {
      toggle.addEventListener("click", function (event) {
        event.stopPropagation();
        setExpanded(!expanded);
      });
    }

    if (handle) {
      var dragStartY = null;
      var didSwipe = false;
      handle.addEventListener("pointerdown", function (event) {
        dragStartY = event.clientY;
        didSwipe = false;
      });
      window.addEventListener("pointerup", function (event) {
        if (dragStartY === null) return;
        var dy = event.clientY - dragStartY;
        dragStartY = null;
        if (dy < -24) {
          didSwipe = true;
          setExpanded(true);
        } else if (dy > 24) {
          didSwipe = true;
          setExpanded(false);
        }
      });
      handle.addEventListener("click", function () {
        if (didSwipe) {
          didSwipe = false;
          return;
        }
        setExpanded(!expanded);
      });
    }

    if (backdrop) {
      backdrop.addEventListener("click", function () {
        setExpanded(false);
      });
    }
  }

  function initInfoTips() {
    var triggers = document.querySelectorAll("[data-info-tip-toggle]");
    if (!triggers.length) return;

    function closeAll() {
      triggers.forEach(function (btn) {
        btn.setAttribute("aria-expanded", "false");
        var id = btn.getAttribute("data-info-tip-toggle");
        var panel = id ? document.getElementById(id) : null;
        if (panel) panel.classList.add("hidden");
      });
    }

    triggers.forEach(function (btn) {
      btn.addEventListener("click", function (event) {
        event.stopPropagation();
        var id = btn.getAttribute("data-info-tip-toggle");
        var panel = id ? document.getElementById(id) : null;
        if (!panel) return;
        var isHidden = panel.classList.contains("hidden");
        closeAll();
        if (isHidden) {
          panel.classList.remove("hidden");
          btn.setAttribute("aria-expanded", "true");
        }
      });
    });

    document.addEventListener("click", closeAll);
    document.addEventListener("keydown", function (event) {
      if (event.key === "Escape") closeAll();
    });
  }

  function initConfirmModal() {
    var modal = document.querySelector("[data-confirm-modal]");
    if (!modal) return;
    var title = modal.querySelector("[data-confirm-title]");
    var message = modal.querySelector("[data-confirm-message]");
    var accept = modal.querySelector("[data-confirm-accept]");
    var dangerIcon = modal.querySelector("[data-confirm-danger-icon]");
    var pendingForm = null;
    var countdown = null;

    function close() {
      modal.classList.add("hidden");
      modal.classList.remove("flex");
      if (countdown) window.clearInterval(countdown);
      countdown = null;
      pendingForm = null;
    }

    document.addEventListener("submit", function (event) {
      var form = event.target;
      if (!(form instanceof HTMLFormElement) || form.method.toLowerCase() !== "post" || !form.hasAttribute("data-confirm")) return;
      if (form.dataset.confirmed === "true") {
        delete form.dataset.confirmed;
        return;
      }
      event.preventDefault();
      pendingForm = form;
      var isDanger = form.dataset.confirmDanger === "true";
      var remaining = isDanger ? 5 : 0;
      title.textContent = form.dataset.confirmTitle || (isDanger ? "Dangerous Action" : "Confirm action");
      message.textContent = form.dataset.confirmMessage || form.getAttribute("data-confirm") || "Are you sure you want to continue?";
      dangerIcon.classList.toggle("hidden", !isDanger);
      accept.disabled = isDanger;
      accept.textContent = isDanger ? "Confirm (5s)" : (form.dataset.confirmButton || "Confirm");
      modal.classList.remove("hidden");
      modal.classList.add("flex");
      if (countdown) window.clearInterval(countdown);
      if (isDanger) {
        countdown = window.setInterval(function () {
          remaining -= 1;
          accept.textContent = "Confirm (" + remaining + "s)";
          if (remaining <= 0) {
            window.clearInterval(countdown);
            countdown = null;
            accept.disabled = false;
          }
        }, 1000);
      }
      modal.querySelector("[data-confirm-cancel]").focus();
    });

    modal.querySelector("[data-confirm-cancel]").addEventListener("click", close);
    accept.addEventListener("click", function () {
      if (!pendingForm || accept.disabled) return;
      var form = pendingForm;
      form.dataset.confirmed = "true";
      close();
      form.requestSubmit();
    });
    modal.addEventListener("click", function (event) { if (event.target === modal) close(); });
    document.addEventListener("keydown", function (event) { if (event.key === "Escape" && !modal.classList.contains("hidden")) close(); });
  }

  function initWorkspaceGuide() {
    var dialog = document.getElementById("rr-workspace-guide");
    if (!dialog || typeof dialog.showModal !== "function") return;
    document.querySelectorAll("[data-open-guide]").forEach(function (button) {
      button.addEventListener("click", function () {
        var menu = document.querySelector("[data-header-menu]");
        if (menu) menu.classList.add("hidden");
        dialog.showModal();
      });
    });
    dialog.querySelectorAll("[data-close-guide]").forEach(function (button) {
      button.addEventListener("click", function () { dialog.close(); });
    });
  }

  function applyPickedDate(button) {
    var panel = button.closest("[data-option-panel]") || document;
    var select = panel.querySelector("[data-date-target]");
    if (!select || !button) return;
    select.value = button.getAttribute("data-pick-date");
    panel.querySelectorAll("[data-pick-date]").forEach(function (item) { item.classList.remove("is-picked"); });
    button.classList.add("is-picked");
  }

  function initRequestOptions() {
    document.querySelectorAll("[data-option-switch]").forEach(function (button) {
      button.addEventListener("click", function () {
        var form = button.closest("form");
        if (!form) return;
        var which = button.getAttribute("data-option-switch");
        form.querySelectorAll("[data-option-switch]").forEach(function (item) {
          var on = item.getAttribute("data-option-switch") === which;
          item.classList.toggle("btn-crimson", on);
          item.classList.toggle("art-text-muted", !on);
        });
        form.querySelectorAll("[data-option-panel]").forEach(function (panel) {
          panel.classList.toggle("hidden", panel.getAttribute("data-option-panel") !== which);
        });
      });
    });
  }

  function initDatePicker() {
    document.querySelectorAll("[data-pick-date]").forEach(function (button) {
      var backup = button.closest("[data-option-panel]") && button.closest("[data-option-panel]").getAttribute("data-option-panel") === "2";
      if (!backup) {
        button.addEventListener("pointerenter", function () { applyPickedDate(button); });
        button.addEventListener("focus", function () { applyPickedDate(button); });
      }
      button.addEventListener("click", function () { applyPickedDate(button); });
    });
    document.querySelectorAll("[data-date-target]").forEach(function (select) {
      select.addEventListener("change", function () {
        var panel = select.closest("[data-option-panel]") || document;
        panel.querySelectorAll("[data-pick-date]").forEach(function (item) {
          item.classList.toggle("is-picked", item.getAttribute("data-pick-date") === select.value);
        });
      });
    });
  }

  function boot() {
    initThemeToggle();
    initHeaderMenu();
    initLiveClock();
    initLiveStatus();
    initAlerts();
    initOtpInputs();
    initOtpCountdown();
    initStudentBottomSheet();
    initInfoTips();
    initConfirmModal();
    initWorkspaceGuide();
    initDatePicker();
    initRequestOptions();
    initCourseCodes();
  }

  function initCourseCodes() {
    document.querySelectorAll("[data-course-code]").forEach(function (select) {
      var target = document.getElementById(select.getAttribute("data-course-code"));
      if (!target) return;
      var apply = function () {
        var option = select.options[select.selectedIndex];
        target.value = option ? option.getAttribute("data-subject") || "" : "";
      };
      select.addEventListener("change", apply);
      apply();
    });
  }

  if (document.readyState === "loading") {
    document.addEventListener("DOMContentLoaded", boot);
  } else {
    boot();
  }
})();
