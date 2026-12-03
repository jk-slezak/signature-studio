export const toPreviewDocument = (signatureHtml: string) =>
  `<!doctype html><html><head><meta charset="utf-8"></head><body style="margin:16px">${signatureHtml}</body></html>`
