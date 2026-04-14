define("ISAIntegrationLog1Page", [], function() {
	return {
		entitySchemaName: "ISAIntegrationLog",
		attributes: {},
		modules: /**SCHEMA_MODULES*/{}/**SCHEMA_MODULES*/,
		details: /**SCHEMA_DETAILS*/{}/**SCHEMA_DETAILS*/,
		businessRules: /**SCHEMA_BUSINESS_RULES*/{}/**SCHEMA_BUSINESS_RULES*/,
		methods: {},
		dataModels: /**SCHEMA_DATA_MODELS*/{}/**SCHEMA_DATA_MODELS*/,
		diff: /**SCHEMA_DIFF*/[
			{
				"operation": "insert",
				"name": "CreatedOn5b426ef6-4e7d-4df2-ad1c-6f664f306c01",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "CreatedOn",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "CreatedByd61775de-46f1-4761-baa3-2bf112f27b5a",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "CreatedBy",
					"enabled": false,
					"contentType": 5
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ISASectionc405aa2c-4001-4d9e-97ab-15b0c7a53919",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "ISASection",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ISARecordIdeb278e05-ff54-4023-aff0-4b7ea2d60721",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 3,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "ISARecordId",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "ISASuccess45a79d20-d236-4fe2-8151-08c7dd104655",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 7,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "ISASuccess",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "ISAEndDated6779751-8f34-4e29-a1e6-94baea1467f0",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 5,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "ISAEndDate",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "ISAStartDate6322b35d-8484-4020-adc5-41fd8c0c3259",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 4,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "ISAStartDate",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "STRING1bda431a-0c00-46f3-b0df-7492e2133ed7",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 1,
						"column": 0,
						"row": 6,
						"layoutName": "ProfileContainer"
					},
					"bindTo": "ISADuration",
					"enabled": false
				},
				"parentName": "ProfileContainer",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "Tab248873a1TabLabel",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tab248873a1TabLabelTabCaption"
					},
					"items": [],
					"order": 0
				},
				"parentName": "Tabs",
				"propertyName": "tabs",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Tab248873a1TabLabelGroup4037e2a6",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tab248873a1TabLabelGroup4037e2a6GroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "Tab248873a1TabLabel",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Tab248873a1TabLabelGridLayoutafea1f43",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "Tab248873a1TabLabelGroup4037e2a6",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "Namefce14979-2d5c-4950-9eae-8a05ca6fbdc4",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 0,
						"layoutName": "Tab248873a1TabLabelGridLayoutafea1f43"
					},
					"bindTo": "Name",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutafea1f43",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "STRING4c814b95-f6ae-45fa-ab0c-627ee431827c",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 1,
						"layoutName": "Tab248873a1TabLabelGridLayoutafea1f43"
					},
					"bindTo": "ISAUrl",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutafea1f43",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "STRING3dc6fed8-eacd-4a2b-b7cf-f1b5a035937f",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "Tab248873a1TabLabelGridLayoutafea1f43"
					},
					"bindTo": "ISAEndpoint",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutafea1f43",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "ISAMethod710c0328-6d2a-40e2-9ee5-28b1cd86d36a",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 0,
						"row": 2,
						"layoutName": "Tab248873a1TabLabelGridLayoutafea1f43"
					},
					"bindTo": "ISAMethod",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutafea1f43",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "STRING2941cdc9-f4ee-434c-a078-6efca370216a",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 2,
						"layoutName": "Tab248873a1TabLabelGridLayoutafea1f43"
					},
					"bindTo": "ISAType",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutafea1f43",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "ISAMessage03570ef4-9a99-4d2b-b835-235a381ea493",
				"values": {
					"layout": {
						"colSpan": 24,
						"rowSpan": 2,
						"column": 0,
						"row": 3,
						"layoutName": "Tab248873a1TabLabelGridLayoutafea1f43"
					},
					"bindTo": "ISAMessage",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutafea1f43",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "Tab248873a1TabLabelGroup2ebc432e",
				"values": {
					"caption": {
						"bindTo": "Resources.Strings.Tab248873a1TabLabelGroup2ebc432eGroupCaption"
					},
					"itemType": 15,
					"markerValue": "added-group",
					"items": []
				},
				"parentName": "Tab248873a1TabLabel",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "Tab248873a1TabLabelGridLayoutca62230b",
				"values": {
					"itemType": 0,
					"items": []
				},
				"parentName": "Tab248873a1TabLabelGroup2ebc432e",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "INTEGERce789c5e-669f-40a4-83a0-3877d9176264",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 0,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISAStatusCode",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 0
			},
			{
				"operation": "insert",
				"name": "STRING3d60b1aa-c53c-4735-8400-aff247ef8c42",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 1,
						"column": 12,
						"row": 1,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISAStatus",
					"enabled": false
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 1
			},
			{
				"operation": "insert",
				"name": "ISARequestHeader072a6b09-0e96-426c-aaba-935710fcbba8",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 3,
						"column": 0,
						"row": 2,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISARequestHeader",
					"enabled": true,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 2
			},
			{
				"operation": "insert",
				"name": "STRINGdb0c1c01-3186-43b4-a01a-d6280da78da5",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 3,
						"column": 12,
						"row": 2,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISAResponseHeader",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 3
			},
			{
				"operation": "insert",
				"name": "STRING5b36cf1f-7e82-44ca-9620-0022d4a3ce17",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 3,
						"column": 0,
						"row": 5,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISARequestCookie",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 4
			},
			{
				"operation": "insert",
				"name": "STRINGaca76f40-6991-4bee-9e6b-98439484c1fe",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 3,
						"column": 12,
						"row": 5,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISAResponseCookie",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 5
			},
			{
				"operation": "insert",
				"name": "STRINGf32cfdda-fa24-4f1d-a9a9-246f3a7abe58",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 2,
						"column": 0,
						"row": 8,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISARequestQueryString",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 6
			},
			{
				"operation": "insert",
				"name": "STRING77bc82f6-8cf7-4ba8-9492-74467887f9dc",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 3,
						"column": 0,
						"row": 10,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISARequestBody",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 7
			},
			{
				"operation": "insert",
				"name": "STRING4a7cd323-2edd-4e3e-ae93-47569c9658c9",
				"values": {
					"layout": {
						"colSpan": 12,
						"rowSpan": 3,
						"column": 12,
						"row": 10,
						"layoutName": "Tab248873a1TabLabelGridLayoutca62230b"
					},
					"bindTo": "ISAResponseBody",
					"enabled": false,
					"contentType": 0
				},
				"parentName": "Tab248873a1TabLabelGridLayoutca62230b",
				"propertyName": "items",
				"index": 8
			},
			{
				"operation": "remove",
				"name": "ESNTab"
			},
			{
				"operation": "remove",
				"name": "ESNFeedContainer"
			},
			{
				"operation": "remove",
				"name": "ESNFeed"
			}
		]/**SCHEMA_DIFF*/
	};
});
