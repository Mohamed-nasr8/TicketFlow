const agents = [
  { id: "5f1b6c2e-7a2d-4e5b-9c1a-2b3d4e5f6071", name: "Sara Ahmed" },
  { id: "a8c3e1d0-4b6f-4a2e-8d19-0c7b5a3e2f14", name: "Omar Hassan" },
  { id: "9e2d7c41-6a85-4f03-b7c2-1d4e8a0b6c53", name: "Lina Farouk" }
];

const limits = {
  title: 200,
  description: 4000,
  resolution: 2000
};

const status = document.querySelector("#status");
const list = document.querySelector("#ticket-list");
const detail = document.querySelector("#detail");
const openCount = document.querySelector("#open-count");
const form = document.querySelector("#create-form");

let selectedId = null;

const createFields = [...form.querySelectorAll("input, textarea")].map(bindField);

form.addEventListener("submit", async (event) => {
  event.preventDefault();
  if (rejectInvalid(createFields)) {
    return;
  }

  const submit = form.querySelector("button");
  submit.disabled = true;
  const body = {
    title: form.title.value.trim(),
    description: form.description.value.trim()
  };

  try {
    const response = await fetch("/tickets", {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(body)
    });

    if (!response.ok) {
      await showProblem(response, form);
      return;
    }

    const created = await response.json();
    form.reset();
    createFields.forEach((field) => field.reset());
    selectedId = created.id;
    setStatus("Ticket created.");
    await refresh();
  } finally {
    submit.disabled = false;
  }
});

async function refresh() {
  const response = await fetch("/tickets/open");
  if (!response.ok) {
    await showProblem(response);
    return;
  }

  const tickets = await response.json();
  openCount.textContent = String(tickets.length);
  list.replaceChildren();

  if (tickets.length === 0) {
    const item = document.createElement("li");
    item.className = "empty-ticket";
    const title = document.createElement("strong");
    title.textContent = "Queue is clear";
    const note = document.createElement("span");
    note.textContent = "New tickets land here.";
    item.append(title, note);
    list.append(item);
  }

  for (const ticket of tickets) {
    const item = document.createElement("li");
    item.className = "ticket";
    const button = document.createElement("button");
    button.type = "button";
    if (ticket.id === selectedId) {
      button.setAttribute("aria-current", "true");
    }
    const title = document.createElement("strong");
    title.textContent = ticket.title;
    const when = document.createElement("small");
    when.textContent = `${shortCode(ticket.id)} · ${formatWhen(ticket.createdAtUtc)}`;
    button.append(title, when);
    button.addEventListener("click", () => {
      selectedId = ticket.id;
      refresh();
    });
    item.append(button);
    list.append(item);
  }

  if (selectedId) {
    await showTicket(selectedId);
  } else {
    showEmptyDetail("Pick a ticket from the queue.");
  }
}

async function showTicket(id) {
  const response = await fetch(`/tickets/${id}`);
  if (response.status === 404) {
    selectedId = null;
    showEmptyDetail("Ticket was not found.");
    return;
  }

  if (!response.ok) {
    await showProblem(response);
    return;
  }

  const ticket = await response.json();
  detail.className = "detail";
  detail.replaceChildren();

  const head = document.createElement("div");
  head.className = "sheet-head";
  const kicker = document.createElement("p");
  kicker.className = "kicker";
  kicker.textContent = shortCode(ticket.id);
  const badge = document.createElement("span");
  badge.className = ticket.status === "Closed" ? "badge closed" : "badge";
  badge.textContent = ticket.status;
  head.append(kicker, badge);

  const title = document.createElement("h3");
  title.textContent = ticket.title;
  const description = document.createElement("p");
  description.className = "story";
  description.textContent = ticket.description;

  detail.append(head, title, description, personRow(ticket.assigneeId));

  if (ticket.resolution) {
    const resolution = document.createElement("blockquote");
    resolution.className = "resolution";
    resolution.textContent = ticket.resolution;
    detail.append(resolution);
  }

  if (ticket.status === "Closed") {
    return;
  }

  const actions = document.createElement("div");
  actions.className = "actions";

  const assignForm = document.createElement("form");
  assignForm.noValidate = true;
  const assignee = mountField(assignForm, {
    id: "assignee",
    name: "assigneeId",
    label: "Assignee",
    kind: "select"
  });
  const select = assignForm.querySelector("select");
  const placeholder = document.createElement("option");
  placeholder.value = "";
  placeholder.textContent = "Choose an assignee";
  select.append(placeholder);
  for (const agent of agents) {
    const option = document.createElement("option");
    option.value = agent.id;
    option.textContent = agent.name;
    select.append(option);
  }
  const assignButton = document.createElement("button");
  assignButton.className = "ghost";
  assignButton.type = "submit";
  assignButton.textContent = "Assign";
  assignForm.append(assignButton);
  assignForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (rejectInvalid([assignee])) {
      return;
    }

    await postAction(
      assignForm,
      `/tickets/${id}/assign`,
      { assigneeId: select.value },
      `Assigned to ${agentName(select.value)}.`);
  });

  const closeForm = document.createElement("form");
  closeForm.noValidate = true;
  const resolution = mountField(closeForm, {
    id: "resolution",
    name: "resolution",
    label: "Resolution",
    kind: "textarea",
    max: limits.resolution,
    rows: 3
  });
  const closeButton = document.createElement("button");
  closeButton.className = "ink";
  closeButton.type = "submit";
  closeButton.textContent = "Close ticket";
  closeForm.append(closeButton);
  closeForm.addEventListener("submit", async (event) => {
    event.preventDefault();
    if (rejectInvalid([resolution])) {
      return;
    }

    await postAction(
      closeForm,
      `/tickets/${id}/close`,
      { resolution: closeForm.resolution.value.trim() },
      "Ticket closed.");
  });

  actions.append(assignForm, closeForm);
  detail.append(actions);
}

function personRow(assigneeId) {
  const row = document.createElement("div");
  row.className = "person";
  const avatar = document.createElement("span");
  const name = document.createElement("strong");
  const role = document.createElement("small");
  role.textContent = "Assignee";

  if (assigneeId) {
    const label = agentName(assigneeId);
    avatar.className = "avatar";
    avatar.textContent = initials(label);
    name.textContent = label;
  } else {
    avatar.className = "avatar empty";
    avatar.textContent = "?";
    name.textContent = "Unassigned";
  }

  const text = document.createElement("div");
  text.append(name, role);
  row.append(avatar, text);
  return row;
}

function showEmptyDetail(message) {
  detail.className = "detail is-empty";
  detail.replaceChildren();
  const title = document.createElement("strong");
  title.textContent = "No ticket open";
  const note = document.createElement("span");
  note.textContent = message;
  detail.append(title, note);
}

async function postAction(formElement, url, body, successMessage) {
  const submit = formElement.querySelector("button");
  submit.disabled = true;
  try {
    const response = await fetch(url, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify(body)
    });

    if (!response.ok) {
      await showProblem(response, formElement);
      return;
    }

    setStatus(successMessage);
    await refresh();
  } finally {
    submit.disabled = false;
  }
}

function mountField(formElement, spec) {
  const field = document.createElement("div");
  field.className = "field";
  const top = document.createElement("div");
  top.className = "field-top";
  const label = document.createElement("label");
  label.htmlFor = spec.id;
  label.textContent = spec.label;
  top.append(label);

  if (spec.max) {
    const count = document.createElement("span");
    count.className = "count";
    count.textContent = `0 / ${spec.max}`;
    top.append(count);
  }

  const error = document.createElement("p");
  error.id = `${spec.id}-error`;
  error.className = "field-error";
  error.hidden = true;
  error.setAttribute("role", "alert");

  const input = spec.kind === "textarea"
    ? document.createElement("textarea")
    : spec.kind === "select"
      ? document.createElement("select")
      : document.createElement("input");

  if (spec.kind === "textarea") {
    input.rows = spec.rows || 4;
  }

  input.id = spec.id;
  input.name = spec.name;
  if (spec.max) {
    input.maxLength = spec.max;
  }
  input.setAttribute("aria-describedby", error.id);

  field.append(top, input, error);
  formElement.append(field);
  return bindField(input);
}

function bindField(input) {
  const field = input.closest(".field");
  const error = field.querySelector(".field-error");
  const count = field.querySelector(".count");
  const max = limits[input.name];

  function paint(showError) {
    const text = messageFor(input.name, input.value);
    if (count && max) {
      const used = input.value.trim().length;
      count.textContent = `${used} / ${max}`;
      count.classList.toggle("near", used >= max * 0.9);
    }

    const invalid = Boolean(showError && text);
    error.hidden = !invalid;
    error.textContent = invalid ? text : "";
    input.setAttribute("aria-invalid", String(invalid));
    input.classList.toggle("invalid", invalid);
    return !text;
  }

  function onEdit() {
    const valid = paint(input.dataset.touched === "true");
    if (valid && status.dataset.client === "true" && !input.form.querySelector(".invalid")) {
      setStatus("");
    }
  }

  input.addEventListener("input", onEdit);
  input.addEventListener("change", onEdit);
  paint(false);

  return {
    name: input.name,
    validate() {
      input.dataset.touched = "true";
      return paint(true);
    },
    show(text) {
      input.dataset.touched = "true";
      error.hidden = false;
      error.textContent = text;
      input.setAttribute("aria-invalid", "true");
      input.classList.add("invalid");
    },
    reset() {
      input.dataset.touched = "false";
      paint(false);
    }
  };
}

function rejectInvalid(fields) {
  const invalid = fields.filter((field) => !field.validate());
  if (invalid.length === 0) {
    return false;
  }

  document.querySelector(`[name="${invalid[0].name}"]`)?.focus();
  setStatus("Check the highlighted fields.", true);
  return true;
}

function messageFor(name, value) {
  const trimmed = value.trim();
  const label = labelFor(name);
  if (!trimmed) {
    return name === "assigneeId" ? "Choose an assignee." : `${label} is required.`;
  }

  const max = limits[name];
  if (max && trimmed.length > max) {
    return `${label} must be ${max} characters or fewer.`;
  }

  return "";
}

function labelFor(name) {
  return {
    title: "Title",
    description: "Description",
    resolution: "Resolution",
    assigneeId: "Assignee"
  }[name] || "This field";
}

function agentName(id) {
  return agents.find((agent) => agent.id === id)?.name ?? id;
}

function initials(name) {
  return name
    .split(" ")
    .filter(Boolean)
    .slice(0, 2)
    .map((part) => part[0])
    .join("")
    .toUpperCase();
}

function shortCode(id) {
  return `#${id.slice(0, 4).toUpperCase()}`;
}

function formatWhen(value) {
  return new Intl.DateTimeFormat("en", {
    month: "short",
    day: "numeric",
    hour: "numeric",
    minute: "2-digit"
  }).format(new Date(value));
}

function setStatus(message, isError = false) {
  status.textContent = message;
  status.classList.toggle("is-error", isError);
  status.dataset.client = isError && message === "Check the highlighted fields." ? "true" : "";
}

async function showProblem(response, formElement) {
  const problem = await readProblem(response);
  if (formElement && applyServerErrors(formElement, problem.errors)) {
    setStatus(problem.title || "The request is invalid.", true);
    return;
  }

  setStatus(problem.message, true);
}

function applyServerErrors(formElement, errors) {
  if (!errors) {
    return false;
  }

  let applied = false;
  for (const [property, messages] of Object.entries(errors)) {
    const name = property.charAt(0).toLowerCase() + property.slice(1);
    const input = formElement.querySelector(`[name="${name}"]`);
    if (!input || !messages?.length) {
      continue;
    }

    const field = input.closest(".field");
    const error = field.querySelector(".field-error");
    error.hidden = false;
    error.textContent = messages[0];
    input.dataset.touched = "true";
    input.setAttribute("aria-invalid", "true");
    input.classList.add("invalid");
    if (!applied) {
      input.focus();
    }
    applied = true;
  }

  return applied;
}

async function readProblem(response) {
  try {
    const problem = await response.json();
    const messages = problem.errors ? Object.values(problem.errors).flat() : [];
    return {
      title: problem.title,
      errors: problem.errors,
      message: messages[0] || problem.title || "The request failed."
    };
  } catch {
    return { message: "The request failed." };
  }
}

showEmptyDetail("Pick a ticket from the queue.");
refresh();
